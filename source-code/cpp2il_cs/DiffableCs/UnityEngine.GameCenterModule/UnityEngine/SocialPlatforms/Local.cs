namespace UnityEngine.SocialPlatforms;

public class Local : ISocialPlatform
{
	private static LocalUser m_LocalUser; //Field offset: 0x0
	private List<UserProfile> m_Friends; //Field offset: 0x10
	private List<UserProfile> m_Users; //Field offset: 0x18
	private List<AchievementDescription> m_AchievementDescriptions; //Field offset: 0x20
	private List<Achievement> m_Achievements; //Field offset: 0x28
	private List<Leaderboard> m_Leaderboards; //Field offset: 0x30
	private Texture2D m_DefaultTexture; //Field offset: 0x38

	public override ILocalUser localUser
	{
		 get { } //Length: 152
	}

	public Local() { }

	private Texture2D CreateDummyTexture(int width, int height) { }

	public override ILocalUser get_localUser() { }

	private void PopulateStaticData() { }

	private override void UnityEngine.SocialPlatforms.ISocialPlatform.Authenticate(ILocalUser user, Action<Boolean> callback) { }

	private override bool UnityEngine.SocialPlatforms.ISocialPlatform.GetLoading(ILeaderboard board) { }

	private bool VerifyUser() { }

}

