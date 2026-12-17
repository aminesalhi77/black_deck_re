namespace PlayFab.Internal;

[Nullable(0)]
[NullableContext(1)]
public class CallRequestContainer
{
	public HttpRequestState HttpState; //Field offset: 0x10
	public HttpWebRequest HttpRequest; //Field offset: 0x18
	public string ApiEndpoint; //Field offset: 0x20
	public string FullUrl; //Field offset: 0x28
	public Byte[] Payload; //Field offset: 0x30
	public string JsonResponse; //Field offset: 0x38
	public PlayFabRequestCommon ApiRequest; //Field offset: 0x40
	public Dictionary<String, String> RequestHeaders; //Field offset: 0x48
	public PlayFabResultCommon ApiResult; //Field offset: 0x50
	public PlayFabError Error; //Field offset: 0x58
	public Action DeserializeResultJson; //Field offset: 0x60
	public Action InvokeSuccessCallback; //Field offset: 0x68
	public Action<PlayFabError> ErrorCallback; //Field offset: 0x70
	public object CustomData; //Field offset: 0x78
	public PlayFabApiSettings settings; //Field offset: 0x80
	public PlayFabAuthenticationContext context; //Field offset: 0x88
	public IPlayFabInstanceApi instanceApi; //Field offset: 0x90

	public CallRequestContainer() { }

}

