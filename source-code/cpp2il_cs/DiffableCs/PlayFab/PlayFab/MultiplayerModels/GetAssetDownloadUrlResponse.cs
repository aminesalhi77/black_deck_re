namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class GetAssetDownloadUrlResponse : PlayFabResultCommon
{
	public string AssetDownloadUrl; //Field offset: 0x20
	public string FileName; //Field offset: 0x28

	public GetAssetDownloadUrlResponse() { }

}

