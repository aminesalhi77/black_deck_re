namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class CreateUploadUrlsRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public List<UploadInfo> Files; //Field offset: 0x20

	public CreateUploadUrlsRequest() { }

}

