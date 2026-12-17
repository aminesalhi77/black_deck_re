namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class GetTitleDataRequest : PlayFabRequestCommon
{
	public List<String> Keys; //Field offset: 0x18
	public string OverrideLabel; //Field offset: 0x20

	public GetTitleDataRequest() { }

}

