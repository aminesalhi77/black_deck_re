namespace BlackDeck;

public sealed class SummonLiveOpsClaimRewardRequestResult : BaseResult
{
	[Nullable(1)]
	public IReadOnlyList<IDataModelItem> Rewards; //Field offset: 0x18

	public SummonLiveOpsClaimRewardRequestResult() { }

}

