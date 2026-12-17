namespace UnityEngine.SocialPlatforms;

public interface ISocialPlatform
{

	public ILocalUser localUser
	{
		 get { } //Length: 0
	}

	public void Authenticate(ILocalUser user, Action<Boolean> callback) { }

	public ILocalUser get_localUser() { }

	public bool GetLoading(ILeaderboard board) { }

}

