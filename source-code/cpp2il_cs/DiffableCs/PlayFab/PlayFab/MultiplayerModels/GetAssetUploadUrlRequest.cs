namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class GetAssetUploadUrlRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public string FileName; //Field offset: 0x20

	public GetAssetUploadUrlRequest() { }

}

