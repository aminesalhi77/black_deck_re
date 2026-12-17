namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class RedeemNintendoEShopInventoryItemsResponse : PlayFabResultCommon
{
	public List<RedemptionFailure> Failed; //Field offset: 0x20
	public List<RedemptionSuccess> Succeeded; //Field offset: 0x28
	public List<String> TransactionIds; //Field offset: 0x30

	public RedeemNintendoEShopInventoryItemsResponse() { }

}

