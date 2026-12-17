namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class RedemptionFailure : PlayFabBaseModel
{
	public string FailureCode; //Field offset: 0x10
	public string FailureDetails; //Field offset: 0x18
	public string MarketplaceTransactionId; //Field offset: 0x20
	public string OfferId; //Field offset: 0x28

	public RedemptionFailure() { }

}

