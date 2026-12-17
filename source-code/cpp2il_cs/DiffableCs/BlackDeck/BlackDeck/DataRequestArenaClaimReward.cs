namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public sealed class DataRequestArenaClaimReward : BaseRewardClaimRequest<DataRequestArenaClaimReward, DataResultArenaClaimReward>
{
	public Leagues League; //Field offset: 0x58
	public int RankOld; //Field offset: 0x5C
	public bool IsAutoClaim; //Field offset: 0x60

	public DataRequestArenaClaimReward() { }

}

