namespace PlayFab.MultiplayerModels;

public class ListContainerImageTagsResponse : PlayFabResultCommon
{
	[Nullable(1)]
	public List<String> Tags; //Field offset: 0x20

	public ListContainerImageTagsResponse() { }

}

