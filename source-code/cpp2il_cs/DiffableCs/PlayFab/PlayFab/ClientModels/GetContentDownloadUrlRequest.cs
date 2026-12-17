namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class GetContentDownloadUrlRequest : PlayFabRequestCommon
{
	public string HttpMethod; //Field offset: 0x18
	public string Key; //Field offset: 0x20
	public Nullable<Boolean> ThruCDN; //Field offset: 0x28

	public GetContentDownloadUrlRequest() { }

}

