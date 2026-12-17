namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class RedeemCouponRequest : PlayFabRequestCommon
{
	public string CatalogVersion; //Field offset: 0x18
	public string CharacterId; //Field offset: 0x20
	public string CouponCode; //Field offset: 0x28
	public Dictionary<String, String> CustomTags; //Field offset: 0x30

	public RedeemCouponRequest() { }

}

