namespace PlayFab.CloudScriptModels;

[Nullable(0)]
[NullableContext(1)]
public class PostFunctionResultForPlayerTriggeredActionRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20
	public ExecuteFunctionResult FunctionResult; //Field offset: 0x28
	public PlayerProfileModel PlayerProfile; //Field offset: 0x30
	public PlayStreamEventEnvelopeModel PlayStreamEventEnvelope; //Field offset: 0x38

	public PostFunctionResultForPlayerTriggeredActionRequest() { }

}

