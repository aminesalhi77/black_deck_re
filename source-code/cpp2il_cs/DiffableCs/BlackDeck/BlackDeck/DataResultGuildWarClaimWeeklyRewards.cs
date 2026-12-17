namespace BlackDeck;

public sealed class DataResultGuildWarClaimWeeklyRewards : BaseResult
{
	[Nullable(1)]
	public IReadOnlyList<IDataModelItem> Rewards; //Field offset: 0x18

	public DataResultGuildWarClaimWeeklyRewards() { }

}

