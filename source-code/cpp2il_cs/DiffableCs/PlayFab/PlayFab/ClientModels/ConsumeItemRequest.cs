namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class ConsumeItemRequest : PlayFabRequestCommon
{
	public string CharacterId; //Field offset: 0x18
	public int ConsumeCount; //Field offset: 0x20
	public Dictionary<String, String> CustomTags; //Field offset: 0x28
	public string ItemInstanceId; //Field offset: 0x30

	public ConsumeItemRequest() { }

}

