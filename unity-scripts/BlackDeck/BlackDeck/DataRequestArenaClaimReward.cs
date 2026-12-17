namespace BlackDeck;

public sealed class DataRequestArenaClaimReward : BaseRewardClaimRequest<DataRequestArenaClaimReward, DataResultArenaClaimReward>
{
	public DataTypes.Leagues League;

	public int RankOld;

	public bool IsAutoClaim;
}
