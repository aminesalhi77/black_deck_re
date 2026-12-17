namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class GetUserInventoryResult : PlayFabResultCommon
{
	public List<ItemInstance> Inventory; //Field offset: 0x20
	public Dictionary<String, Int32> VirtualCurrency; //Field offset: 0x28
	public Dictionary<String, VirtualCurrencyRechargeTime> VirtualCurrencyRechargeTimes; //Field offset: 0x30

	public GetUserInventoryResult() { }

}

