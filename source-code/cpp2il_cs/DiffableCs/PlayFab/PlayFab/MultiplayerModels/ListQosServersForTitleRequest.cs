namespace PlayFab.MultiplayerModels;

public class ListQosServersForTitleRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public Nullable<Boolean> IncludeAllRegions; //Field offset: 0x20

	public ListQosServersForTitleRequest() { }

}

