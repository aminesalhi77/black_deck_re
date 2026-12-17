namespace UnityEngine.SocialPlatforms;

public interface ILeaderboard
{
	bool loading { get; }

	string id { get; }

	UserScope userScope { get; }

	Range range { get; }

	TimeScope timeScope { get; }
}
