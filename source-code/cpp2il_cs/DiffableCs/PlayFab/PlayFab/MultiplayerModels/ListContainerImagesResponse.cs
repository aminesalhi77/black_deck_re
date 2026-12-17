namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class ListContainerImagesResponse : PlayFabResultCommon
{
	public List<String> Images; //Field offset: 0x20
	public int PageSize; //Field offset: 0x28
	public string SkipToken; //Field offset: 0x30

	public ListContainerImagesResponse() { }

}

