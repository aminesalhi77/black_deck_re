namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class GetUserDataRequest : PlayFabRequestCommon
{
	public Nullable<UInt32> IfChangedFromDataVersion; //Field offset: 0x18
	public List<String> Keys; //Field offset: 0x20
	public string PlayFabId; //Field offset: 0x28

	public GetUserDataRequest() { }

}

