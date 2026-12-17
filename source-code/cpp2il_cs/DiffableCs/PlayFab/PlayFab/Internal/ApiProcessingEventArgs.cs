namespace PlayFab.Internal;

[Nullable(0)]
[NullableContext(1)]
public class ApiProcessingEventArgs
{
	public string ApiEndpoint; //Field offset: 0x10
	public ApiProcessingEventType EventType; //Field offset: 0x18
	public PlayFabRequestCommon Request; //Field offset: 0x20
	public PlayFabResultCommon Result; //Field offset: 0x28

	public ApiProcessingEventArgs() { }

	public TRequest GetRequest() { }

}

