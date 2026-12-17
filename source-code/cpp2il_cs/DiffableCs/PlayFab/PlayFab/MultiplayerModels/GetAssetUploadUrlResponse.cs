namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class GetAssetUploadUrlResponse : PlayFabResultCommon
{
	public string AssetUploadUrl; //Field offset: 0x20
	public string FileName; //Field offset: 0x28

	public GetAssetUploadUrlResponse() { }

}

