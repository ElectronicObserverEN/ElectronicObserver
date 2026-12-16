using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ElectronicObserver.Avalonia.UseItemViewer;
using ElectronicObserver.Behaviors.PersistentColumns;

namespace ElectronicObserver.Common.Datagrid;

public partial class DataGridViewModel<T> : ObservableObject
{
	public List<ColumnProperties> ColumnProperties { get; set; } = [];
	public List<SortDescription> SortDescriptions { get; set; } = [];

	public DataGridTranslationViewModel DataGrid { get; } = new();

	public ICollectionView Items { get; private set; }
	public ObservableCollection<T> ItemsSource { get; set; }
	public IDataGridFilterViewModel<T>? FilterViewModel { get; }

	public DataGridViewModel(
		ObservableCollection<T> items,
		IDataGridFilterViewModel<T>? filterViewModel = null) : this(filterViewModel)
	{
		ItemsSource = items;
	}

	public DataGridViewModel(IDataGridFilterViewModel<T>? filterViewModel = null)
	{
		ItemsSource = [];
		Items = CollectionViewSource.GetDefaultView(ItemsSource);

		PropertyChanged += DataGridViewModel_PropertyChanged;

		FilterViewModel = filterViewModel;
		FilterViewModel?.PropertyChanged += Filter_PropertyChanged;
	}

	private void DataGridViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName is nameof(Items) or nameof(SortDescriptions) or nameof(FilterValue) or nameof(FilterViewModel))
		{
			Items.Filter = CollectionFilter;

			Items.SortDescriptions.Clear();

			foreach (SortDescription sortDescription in SortDescriptions)
			{
				Items.SortDescriptions.Add(sortDescription);
			}
		}

		if (e.PropertyName is nameof(ItemsSource))
		{
			Items = CollectionViewSource.GetDefaultView(ItemsSource);
		}
	}

	private void Filter_PropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		Items.Refresh();
	}

	#region Filtering
	public Func<T, bool>? FilterValue { get; set; }

	private bool CollectionFilter(object item)
	{
		if (item is not T typedItem) return false;
		
		if (FilterValue is not null)
		{
			return FilterValue(typedItem);
		}

		if (FilterViewModel is not null)
		{
			return FilterViewModel.MatchesFilter(typedItem);
		}

		return true;

	}
	#endregion

	#region Data manipulation
	public void AddRange(IEnumerable<T> items)
	{
		List<T> newCollection = [.. ItemsSource];
		newCollection.AddRange(items);

		ItemsSource = [with(newCollection)];
	}
	#endregion

	[RelayCommand]
	private void OpenColumnSelector()
	{
		List<ColumnViewModel> columns = ColumnProperties
			.Select(column => new ColumnViewModel(column))
			.ToList();

		ColumnSelectorView columnSelectionView = new(new() { Columns = columns });

		if (columnSelectionView.ShowDialog() == true)
		{
			// Apply changes
			foreach (ColumnViewModel column in columns)
			{
				column.SaveChanges();
			}

			// Trigger PropertyChanged "manually"
			ColumnProperties = columns
				.Select(col => col.ColumnProperties)
				.OfType<ColumnProperties>()
				.ToList();
		}
	}

	[RelayCommand]
	private void HideColumn(object columnHeader)
	{
		string headerText = columnHeader switch
		{
			string stringHeader => stringHeader,
			UseItemIcon icon => icon.Type.NameTranslated(),
			_ => "",
		};

		ColumnProperties? column = ColumnProperties.FirstOrDefault(col => headerText == col.Header);

		if (column is not null)
		{
			column.Visibility = System.Windows.Visibility.Collapsed;

			// Trigger PropertyChanged "manually"
			ColumnProperties = [with(ColumnProperties)];
		}
	}

	[RelayCommand]
	private void ClearSorting()
	{
		SortDescriptions = [];
	}
}
