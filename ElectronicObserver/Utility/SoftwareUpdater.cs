using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using ElectronicObserver.Avalonia.Translation;
using ElectronicObserver.Core.Types;
using ElectronicObserver.Data;
using ElectronicObserver.ViewModels.Translations;

namespace ElectronicObserver.Utility;

public class SoftwareUpdater
{
	private static JsonSerializerOptions JsonSerializerOptions { get; } = new()
	{
		WriteIndented = true,
	};

	private static bool WaitForRestart { get; set; }

	public static SoftwareUpdateData CurrentDataVersion { get; set; } = new();
	public static SoftwareUpdateData LatestDataVersion { get; set; } = new();

	public static TranslationUpdateData CurrentTranslationVersion { get; set; } = new();
	public static TranslationUpdateData LatestTranslationVersion { get; set; } = new();

	private static string CurrentTranslationLanguage => Configuration.Config.UI.Culture switch
	{
		// Japanese translations don't exist, so fall back to English
		"ja-JP" => "en-US",
		string culture => culture,
	};

	private static Uri DataUpdateURL => new($"{Configuration.Config.Control.UpdateRepoURL}/update.json");
	private static Uri TranslationUpdateURL => new($"{Configuration.Config.Control.UpdateRepoURL}/Translations/{CurrentTranslationLanguage}/update.json");

	private static string DataUpdateFile => Path.Join(DataConstants.WorkingFolder, "update.json");
	private static string TranslationUpdateFile => Path.Join(DataConstants.TranslationFolder(CurrentTranslationLanguage), "update.json");

	public static string DownloadProgressString { get; private set; } = "";

	public static SoftwareDownloadTranslationViewModel SoftwareDownload { get; } = new();

	/// <summary>
	/// Perform software update in background 
	/// </summary>
	public static async Task UpdateSoftware()
	{
		if (WaitForRestart) return;

		if (!Directory.Exists(DataConstants.AppDataFolder))
			Directory.CreateDirectory(DataConstants.AppDataFolder);

		var url = LatestDataVersion.AppDownloadUrl;
		if (url != string.Empty)
		{
			try
			{
				Logger.Add(1, string.Format(SoftwareInformationResources.StartedDownloadingUpdate, url));
				await DownloadUpdate(url);
				Logger.Add(1, SoftwareInformationResources.DownloadFinished);
			}
			catch
			{
				return;
			}
		}

		try
		{
			await DownloadUpdater();
		}
		catch
		{
			return;
		}

		var updaterFile = AppDomain.CurrentDomain.SetupInformation.ApplicationBase + @"\EOUpdater.exe";
		if (!File.Exists(updaterFile)) return;
		var updater = new Process
		{
			StartInfo =
			{
				FileName = updaterFile,
				UseShellExecute = false,
				CreateNoWindow = false,
				Arguments = "--restart"
			}
		};
		updater.Start();
		Logger.Add(2, SoftwareInformationResources.CloseElectronicObserverToCompleteTheUpdate);
		WaitForRestart = true;
	}

	public static async Task PeriodicUpdateCheckAsync(CancellationToken cancellationToken)
	{
		while (true)
		{
			// Check for update every 1 hour.
			await Task.Delay(TimeSpan.FromHours(1), cancellationToken);
			await CheckUpdateAsync();
		}
	}

	/// <summary>
	/// Check for update data, but only update translation data and game related data (Fit bonuses, equipment upgrades, ...)
	/// </summary>
	public static async Task CheckUpdateAsync()
	{
		Directory.CreateDirectory(Path.GetDirectoryName(TranslationUpdateFile)!);
		Directory.CreateDirectory(Path.Combine(Path.GetDirectoryName(DataUpdateFile)!, "Data"));

		try
		{
			await ReadRemoteAndLocalUpdateData();

			List<(string FileName, DataType Type)> downloadList = GetDownloadList();

			bool needReload = downloadList.Count > 0;

			List<Task> taskList = [.. downloadList.Select(item => Task.Run(() => DownloadData(item.FileName, item.Type)))];

			await Task.WhenAll(taskList);

			{
				// hack: temp fix for updating from pre-5.4.4
				string filename = GetFullPath("QuestTrackersV2.json", DataType.Data);
				string path = Path.Combine(DataConstants.WorkingFolder, filename);

				if (!File.Exists(path))
				{
					await DownloadData("QuestTrackersV2.json", DataType.Data);
					needReload = true;
				}
			}

			if (needReload)
			{
				await KCDatabase.Instance.Translation.Initialize();
				await Application.Current.Dispatcher.InvokeAsync(KCDatabase.Instance.SystemQuestTrackerManager.Load);
				Logger.Add(2, SoftwareInformationResources.TranslationFilesUpdated);
			}

			CurrentDataVersion = LatestDataVersion;
			CurrentTranslationVersion = LatestTranslationVersion;

			// only save known update metadata instead of the entire update.json
			// this is to avoid older versions updating metadata without having the logic to download the actual data
			await File.WriteAllTextAsync(DataUpdateFile, JsonSerializer.Serialize(CurrentDataVersion, JsonSerializerOptions));
			await File.WriteAllTextAsync(TranslationUpdateFile, JsonSerializer.Serialize(CurrentTranslationVersion, JsonSerializerOptions));
		}
		catch (Exception e)
		{
			Logger.Add(3, SoftwareInformationResources.FailedToObtainUpdateData + e);
		}
	}

	private static List<(string FileName, DataType Type)> GetDownloadList()
	{
		List<(string FileName, DataType Type)> downloadList = [];

		if (CurrentTranslationVersion.Equipment != LatestTranslationVersion.Equipment)
		{
			downloadList.Add(("equipment.json", DataType.Translation));
		}

		if (CurrentTranslationVersion.Expedition != LatestTranslationVersion.Expedition)
		{
			downloadList.Add(("expedition.json", DataType.Translation));
		}

		if (CurrentDataVersion.Destination != LatestDataVersion.Destination)
		{
			downloadList.Add((("destination.json", DataType.Data)));
		}

		if (CurrentTranslationVersion.Operation != LatestTranslationVersion.Operation)
		{
			downloadList.Add(("operation.json", DataType.Translation));
		}

		if (CurrentTranslationVersion.Quest != LatestTranslationVersion.Quest)
		{
			downloadList.Add(("quest.json", DataType.Translation));
		}

		if (CurrentTranslationVersion.Ship != LatestTranslationVersion.Ship)
		{
			downloadList.Add(("ship.json", DataType.Translation));
		}

		if (CurrentDataVersion.QuestTrackers2 < LatestDataVersion.QuestTrackers2)
		{
			downloadList.Add(("QuestTrackersV2.json", DataType.Data));
		}

		if (CurrentDataVersion.QuestsMetadata < LatestDataVersion.QuestsMetadata)
		{
			downloadList.Add(("QuestsMetadata.json", DataType.Data));
		}

		if (CurrentDataVersion.EventLocks < LatestDataVersion.EventLocks)
		{
			downloadList.Add(("Locks.json", DataType.Data));
		}

		if (CurrentTranslationVersion.LockTranslations < LatestTranslationVersion.LockTranslations)
		{
			downloadList.Add(("Locks.json", DataType.Translation));
		}

		if (CurrentDataVersion.FitBonuses < LatestDataVersion.FitBonuses)
		{
			downloadList.Add(("FitBonuses.json", DataType.Data));
		}

		if (CurrentDataVersion.EquipmentUpgrades < LatestDataVersion.EquipmentUpgrades)
		{
			downloadList.Add(("EquipmentUpgrades.json", DataType.Data));
		}

		return downloadList;
	}

	/// <summary>
	/// Read remote (EO repository) and local update data to compare them later and download the required updates
	/// </summary>
	/// <returns></returns>
	private static async Task ReadRemoteAndLocalUpdateData()
	{
		using HttpClient client = new();
		using HttpResponseMessage dataUpdateResponse = await client.GetAsync(DataUpdateURL);
		using HttpResponseMessage translationUpdateResponse = await client.GetAsync(TranslationUpdateURL);

		string dataUpdateData = await dataUpdateResponse.Content.ReadAsStringAsync();
		string translationUpdateData = await translationUpdateResponse.Content.ReadAsStringAsync();

		bool updateDataReceived = !string.IsNullOrEmpty(dataUpdateData) && !string.IsNullOrEmpty(translationUpdateData);

		if (updateDataReceived)
		{
			(LatestDataVersion, LatestTranslationVersion) = ParseUpdate(dataUpdateData, translationUpdateData);
		}

		bool filesDoesntExist = !File.Exists(DataUpdateFile) || !File.Exists(TranslationUpdateFile);

		if (filesDoesntExist && updateDataReceived)
		{
			await File.WriteAllTextAsync(DataUpdateFile, dataUpdateData);
			await File.WriteAllTextAsync(TranslationUpdateFile, translationUpdateData);

			CurrentDataVersion = new();
			CurrentTranslationVersion = new();
		}
		else
		{
			string dataFileContent = File.ReadAllText(DataUpdateFile);
			string translationFileContent = File.ReadAllText(TranslationUpdateFile);
			(CurrentDataVersion, CurrentTranslationVersion) = ParseUpdate(dataFileContent, translationFileContent);
		}
	}

	private static async Task DownloadUpdater()
	{
		try
		{
			using HttpClient client = new();

			var url = @"https://raw.githubusercontent.com/ElectronicObserverEN/Data/master/Data/EOUpdater.exe";
			var updaterFile = AppDomain.CurrentDomain.SetupInformation.ApplicationBase + @"\EOUpdater.exe";

			Progress<float> progress = new();
			progress.ProgressChanged += (_, progress) => DownloadProgressString = string.Format(SoftwareDownload.Update_DownloadingUpdater, progress);

			using FileStream file = new(updaterFile, FileMode.Create);
			await client.DownloadDataAsync(url, file, progress);

			Logger.Add(1, SoftwareInformationResources.UpdaterDownloadFinished);
		}
		catch (Exception e)
		{
			Logger.Add(3, SoftwareInformationResources.FailedToDownloadUpdater + e);
			throw;
		}
		finally
		{
			DownloadProgressString = "";
		}
	}

	private static async Task DownloadUpdate(string url)
	{
		try
		{
			using HttpClient client = new();
			string tempFile = Path.Join(DataConstants.AppDataFolder, "latest.zip");

			Console.WriteLine(SoftwareInformationResources.DownloadingUpdate);

			Progress<float> progress = new();
			progress.ProgressChanged += (_, progress) => DownloadProgressString = string.Format(SoftwareDownload.Update_DownloadingUpdate, progress);

			await using FileStream file = new(tempFile, FileMode.Create);
			await client.DownloadDataAsync(url, file, progress);
		}
		catch (Exception e)
		{
			Logger.Add(3, SoftwareInformationResources.FailedToDownloadElectronicObserver + e.Message);
			throw;
		}
		finally
		{
			DownloadProgressString = "";
		}
	}

	private static (SoftwareUpdateData, TranslationUpdateData) ParseUpdate(string dataJson, string translationJson)
	{
		try
		{
			SoftwareUpdateData? data = JsonSerializer.Deserialize<SoftwareUpdateData>(dataJson);
			TranslationUpdateData? translations = JsonSerializer.Deserialize<TranslationUpdateData>(translationJson);

			if (data is not null && translations is not null)
			{
				return (data, translations);
			}
		}
		catch (Exception e)
		{
			Logger.Add(3, SoftwareInformationResources.FailedToParseUpdateData + e.ToString());
		}

		return (new(), new());
	}


	private static string GetFullPath(string fileName, DataType type) => type switch
	{
		DataType.Translation => Path.Combine("Translations", CurrentTranslationLanguage, fileName),
		DataType.Data => Path.Combine("Data", fileName),
		DataType.None => fileName,
	};

	public static async Task DownloadData(string filename, DataType type)
	{
		filename = GetFullPath(filename, type);

		string path = Path.Combine(DataConstants.WorkingFolder, filename);
		string url = Path.Combine(Configuration.Config.Control.UpdateRepoURL.AbsoluteUri, filename);

		try
		{
			using HttpClient client = new();
			using HttpResponseMessage response = await client.GetAsync(url);

			response.EnsureSuccessStatusCode();

			await File.WriteAllTextAsync(path, await response.Content.ReadAsStringAsync());

			if (filename.Contains("update.json") == false)
			{
				Logger.Add(1, string.Format(SoftwareInformationResources.FileUpdated, filename));
			}
		}
		catch (Exception e)
		{
			Logger.Add(3, string.Format(SoftwareInformationResources.FailedToUpdateFile, filename, e.Message));
			throw;
		}
	}
}
