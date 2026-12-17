namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class RedemptionSuccess : PlayFabBaseModel
{
	public string MarketplaceTransactionId; //Field offset: 0x10
	public string OfferId; //Field offset: 0x18
	public DateTime SuccessTimestamp; //Field offset: 0x20

	public RedemptionSuccess() { }

}

