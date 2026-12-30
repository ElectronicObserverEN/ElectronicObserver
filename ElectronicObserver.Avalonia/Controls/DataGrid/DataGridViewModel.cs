using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using Avalonia.Collections;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ElectronicObserver.Avalonia.Behaviors.PersistentColumns;

namespace ElectronicObserver.Avalonia.Controls.DataGrid;

public partial class DataGridViewModel<T> : ObservableObject
{
	[ObservableProperty] public partial ObservableCollection<ColumnModel> ColumnProperties { get; set; } = [];
	public ObservableCollection<SortDescriptionModel> SortDescriptions { get; } = [];

	public DataGridCollectionView Items { get; private set; }
	private ObservableCollection<T> ItemsSource { get; }
	private IDataGridFilterViewModel<T>? FilterViewModel { get; }

	public DataGridViewModel(ObservableCollection<T> items, IDataGridFilterViewModel<T>? filterViewModel)
	{
		ItemsSource = items;
		Items = new(ItemsSource) { Filter = CollectionFilter };

		PropertyChanged += DataGridViewModel_PropertyChanged;
		SortDescriptions.CollectionChanged += SortDescriptions_CollectionChanged;

		FilterViewModel = filterViewModel;
		FilterViewModel?.PropertyChanged += Filter_PropertyChanged;
	}

	private void DataGridViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName is nameof(Items))
		{
			Items.Filter = CollectionFilter;
		}

		if (e.PropertyName is nameof(ItemsSource))
		{
			Items = new(ItemsSource);
		}
	}

	private void SortDescriptions_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
	{
		using IDisposable _ = Items.DeferRefresh();

		Items.SortDescriptions.Clear();

		foreach (SortDescriptionModel sortDescription in SortDescriptions)
		{
			Items.SortDescriptions.Add(DataGridSortDescription.FromPath(sortDescription.PropertyPath,
				sortDescription.Direction));
		}
	}

	private void Filter_PropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		Items.Refresh();
	}

	private bool CollectionFilter(object? item)
	{
		if (item is not T typedItem) return false;
		if (FilterViewModel is null) return true;

		return FilterViewModel.MatchesFilter(typedItem);
	}

	/*
	todo: this can't work without an avalonia window
	
	[RelayCommand]
	private async Task OpenColumnSelector()
	{
		List<ColumnViewModel> columns = [.. ColumnProperties.Select(column => new ColumnViewModel(column))];

		ColumnSelectorViewModel selectorViewModel = new() { Columns = columns };
		ColumnSelectorWindow columnSelector = new(selectorViewModel);

		await columnSelector.ShowDialog();

		if (selectorViewModel.DialogResult is true)
		{
			foreach (ColumnViewModel column in columns)
			{
				column.SaveChanges();
			}

			RaiseColumnPropertiesChanged();
		}
	}
	*/

	[RelayCommand]
	private void HideColumn(object columnHeader)
	{
		string headerText = columnHeader switch
		{
			string stringHeader => stringHeader,
			_ => "",
		};

		ColumnModel? column = ColumnProperties.FirstOrDefault(col => headerText == col.Header);

		if (column is not null)
		{
			column.IsVisible = false;

			RaiseColumnPropertiesChanged();
		}
	}

	[RelayCommand]
	private void ClearSorting()
	{
		SortDescriptions.Clear();
	}

	public void RaiseColumnPropertiesChanged()
	{
		ColumnProperties = [.. ColumnProperties];
	}
}
