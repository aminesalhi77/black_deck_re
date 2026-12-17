namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataResultArenaClaimReward : BaseResult
{
	public IReadOnlyList<IDataModelItem> Rewards; //Field offset: 0x18
	public IReadOnlyList<IDataModelItem> RewardsTop100; //Field offset: 0x20

	public DataResultArenaClaimReward() { }

}

