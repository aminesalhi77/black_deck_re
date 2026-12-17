namespace BlackDeck;

public class CheatArenaUnclaimedRewardRequest : BaseRequest<CheatArenaUnclaimedRewardRequest, CheatArenaUnclaimedRewardResult>
{
	public DataTypes.Leagues league;

	public int position;
}
