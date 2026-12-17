namespace PlayFab.ClientModels;

public class RedeemCouponResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<ItemInstance> GrantedItems; //Field offset: 0x20

	public RedeemCouponResult() { }

}

