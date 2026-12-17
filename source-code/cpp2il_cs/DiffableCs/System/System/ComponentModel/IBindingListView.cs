namespace System.ComponentModel;

public interface IBindingListView : IBindingList, IList, ICollection, IEnumerable
{

	public string Filter
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public ListSortDescriptionCollection SortDescriptions
	{
		 get { } //Length: 0
	}

	public bool SupportsAdvancedSorting
	{
		 get { } //Length: 0
	}

	public bool SupportsFiltering
	{
		 get { } //Length: 0
	}

	public void ApplySort(ListSortDescriptionCollection sorts) { }

	public string get_Filter() { }

	public ListSortDescriptionCollection get_SortDescriptions() { }

	public bool get_SupportsAdvancedSorting() { }

	public bool get_SupportsFiltering() { }

	public void RemoveFilter() { }

	public void set_Filter(string value) { }

}

