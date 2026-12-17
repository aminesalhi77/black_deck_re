namespace PlayFab.EconomyModels;

public class FilterOptions : PlayFabBaseModel
{
	[Nullable(1)]
	public string Filter; //Field offset: 0x10
	public Nullable<Boolean> IncludeAllItems; //Field offset: 0x18

	public FilterOptions() { }

}

