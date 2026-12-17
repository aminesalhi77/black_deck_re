using System;

namespace UnityEngine.SocialPlatforms;

public interface ISocialPlatform
{
	ILocalUser localUser { get; }

	void Authenticate(ILocalUser user, Action<bool> callback);

	bool GetLoading(ILeaderboard board);
}
