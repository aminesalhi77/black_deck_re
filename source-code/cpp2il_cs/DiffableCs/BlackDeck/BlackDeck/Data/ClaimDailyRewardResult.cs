namespace BlackDeck.Data;

public sealed class ClaimDailyRewardResult : BaseResult
{
	[Nullable(1)]
	public IReadOnlyList<IDataModelItem> Rewards; //Field offset: 0x18

	public ClaimDailyRewardResult() { }

}

