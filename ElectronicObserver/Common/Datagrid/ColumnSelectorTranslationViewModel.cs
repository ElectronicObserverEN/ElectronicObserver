using ElectronicObserver.ViewModels.Translations;
using ElectronicObserver.Avalonia.Controls.DataGrid.ColumnSelector;

namespace ElectronicObserver.Common.Datagrid;

public class ColumnSelectorTranslationViewModel : TranslationBaseViewModel
{
	public string Column => ColumnSelectorResources.Instance.Column;
	public string Visible => ColumnSelectorResources.Instance.Visible;
	public string Ok => ColumnSelectorResources.Instance.Ok;
	public string Cancel => ColumnSelectorResources.Instance.Cancel;
	public string ColumnsSelection => ColumnSelectorResources.Instance.ColumnsSelection;
	public string ColumnFreezeNumber => ColumnSelectorResources.Instance.ColumnFreezeNumber;
}
