namespace BlackDeck;

public sealed class DataResultGuildWarClaimDailyRewards : BaseResult
{
	[Nullable(1)]
	public IReadOnlyList<IGuildWarDayliReward> Rewards; //Field offset: 0x18

	public DataResultGuildWarClaimDailyRewards() { }

}

