namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class GetCharacterDataRequest : PlayFabRequestCommon
{
	public string CharacterId; //Field offset: 0x18
	public Nullable<UInt32> IfChangedFromDataVersion; //Field offset: 0x20
	public List<String> Keys; //Field offset: 0x28
	public string PlayFabId; //Field offset: 0x30

	public GetCharacterDataRequest() { }

}

