namespace GooglePlayGames.BasicApi;

public class ScorePageToken
{
	private string mId;

	private object mInternalObject;

	private LeaderboardCollection mCollection;

	private LeaderboardTimeSpan mTimespan;

	private ScorePageDirection mDirection;

	public LeaderboardCollection Collection => (LeaderboardCollection)0;

	public LeaderboardTimeSpan TimeSpan => (LeaderboardTimeSpan)0;

	public ScorePageDirection Direction => (ScorePageDirection)0;

	public string LeaderboardId => null;

	internal object InternalObject => null;

	internal ScorePageToken(object internalObject, string id, LeaderboardCollection collection, LeaderboardTimeSpan timespan, ScorePageDirection direction)
	{
	}
}
