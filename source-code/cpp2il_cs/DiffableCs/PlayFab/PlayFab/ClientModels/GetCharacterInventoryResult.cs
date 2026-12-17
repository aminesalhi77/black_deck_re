namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class GetCharacterInventoryResult : PlayFabResultCommon
{
	public string CharacterId; //Field offset: 0x20
	public List<ItemInstance> Inventory; //Field offset: 0x28
	public Dictionary<String, Int32> VirtualCurrency; //Field offset: 0x30
	public Dictionary<String, VirtualCurrencyRechargeTime> VirtualCurrencyRechargeTimes; //Field offset: 0x38

	public GetCharacterInventoryResult() { }

}

