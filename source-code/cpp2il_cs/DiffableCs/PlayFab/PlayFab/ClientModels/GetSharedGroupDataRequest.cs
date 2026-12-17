namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class GetSharedGroupDataRequest : PlayFabRequestCommon
{
	public Nullable<Boolean> GetMembers; //Field offset: 0x18
	public List<String> Keys; //Field offset: 0x20
	public string SharedGroupId; //Field offset: 0x28

	public GetSharedGroupDataRequest() { }

}

