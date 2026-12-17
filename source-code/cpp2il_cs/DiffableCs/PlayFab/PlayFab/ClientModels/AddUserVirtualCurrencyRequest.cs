namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class AddUserVirtualCurrencyRequest : PlayFabRequestCommon
{
	public int Amount; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20
	public string VirtualCurrency; //Field offset: 0x28

	public AddUserVirtualCurrencyRequest() { }

}

