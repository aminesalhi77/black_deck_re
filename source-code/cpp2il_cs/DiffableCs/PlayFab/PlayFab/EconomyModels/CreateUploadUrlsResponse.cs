namespace PlayFab.EconomyModels;

public class CreateUploadUrlsResponse : PlayFabResultCommon
{
	[Nullable(1)]
	public List<UploadUrlMetadata> UploadUrls; //Field offset: 0x20

	public CreateUploadUrlsResponse() { }

}

