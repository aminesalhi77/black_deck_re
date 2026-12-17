namespace GooglePlayGames;

[Nullable(0)]
[NullableContext(1)]
public class PlayGamesPlatform : ISocialPlatform
{
	[CompilerGenerated]
	private sealed class <>c__71
	{
		[Nullable(0)]
		public static readonly <>c__71<T> <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Action<T> <>9__71_0; //Field offset: 0x0

		private static <>c__71`1() { }

		public <>c__71`1() { }

		[NullableContext(0)]
		internal void <ToOnGameThread>b__71_0(T <p0>) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Action<INearbyConnectionClient> callback; //Field offset: 0x10

		public <>c__DisplayClass22_0() { }

		internal void <InitializeNearby>b__0(INearbyConnectionClient client) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		[Nullable(0)]
		public Action<Boolean> callback; //Field offset: 0x10

		public <>c__DisplayClass26_0() { }

		internal void <Authenticate>b__0(SignInStatus status) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Action<Boolean, String> callback; //Field offset: 0x10

		public <>c__DisplayClass27_0() { }

		internal void <Authenticate>b__0(SignInStatus status) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass36_0
	{
		[Nullable(0)]
		public string achievementID; //Field offset: 0x10
		public double progress; //Field offset: 0x18
		[Nullable(0)]
		public PlayGamesPlatform <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public Action<Boolean> callback; //Field offset: 0x28

		public <>c__DisplayClass36_0() { }

		internal void <ReportProgress>b__0(Achievement[] ach) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass42_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Action<IAchievementDescription[]> callback; //Field offset: 0x10

		public <>c__DisplayClass42_0() { }

		internal void <LoadAchievementDescriptions>b__0(Achievement[] ach) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass43_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Action<IAchievement[]> callback; //Field offset: 0x10

		public <>c__DisplayClass43_0() { }

		internal void <LoadAchievements>b__0(Achievement[] ach) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass47_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Action<IScore[]> callback; //Field offset: 0x10

		public <>c__DisplayClass47_0() { }

		internal void <LoadScores>b__0(LeaderboardScoreData scoreData) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass59_0
	{
		[Nullable(0)]
		public PlayGamesPlatform <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public ILeaderboard board; //Field offset: 0x18
		[Nullable(0)]
		public Action<Boolean> callback; //Field offset: 0x20

		public <>c__DisplayClass59_0() { }

		internal void <LoadScores>b__0(LeaderboardScoreData scoreData) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass67_0
	{
		[Nullable(0)]
		public PlayGamesPlatform <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public PlayGamesLeaderboard board; //Field offset: 0x18
		[Nullable(0)]
		public Action<Boolean> callback; //Field offset: 0x20

		public <>c__DisplayClass67_0() { }

		internal void <HandleLoadingScores>b__0(LeaderboardScoreData nextScoreData) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass70_0
	{
		[Nullable(0)]
		public Action<T> callback; //Field offset: 0x0
		[Nullable(0)]
		public T data; //Field offset: 0x0

		public <>c__DisplayClass70_0`1() { }

		internal void <InvokeCallbackOnGameThread>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass71_0
	{
		[Nullable(0)]
		public Action<T> toConvert; //Field offset: 0x0

		public <>c__DisplayClass71_0`1() { }

		[NullableContext(0)]
		internal void <ToOnGameThread>b__1(T val) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass71_1
	{
		[Nullable(0)]
		public T val; //Field offset: 0x0
		[Nullable(0)]
		public <>c__DisplayClass71_0<T> CS$<>8__locals1; //Field offset: 0x0

		public <>c__DisplayClass71_1`1() { }

		internal void <ToOnGameThread>b__2() { }

	}

	private static PlayGamesPlatform sInstance; //Field offset: 0x0
	private static bool sNearbyInitializePending; //Field offset: 0x8
	private static INearbyConnectionClient sNearbyConnectionClient; //Field offset: 0x10
	private PlayGamesLocalUser mLocalUser; //Field offset: 0x10
	private IPlayGamesClient mClient; //Field offset: 0x18
	private string mDefaultLbUi; //Field offset: 0x20
	private Dictionary<String, String> mIdMap; //Field offset: 0x28

	public static bool DebugLogEnabled
	{
		 get { } //Length: 136
		 set { } //Length: 144
	}

	public IEventsClient Events
	{
		 get { } //Length: 164
	}

	public static PlayGamesPlatform Instance
	{
		 get { } //Length: 228
	}

	public override ILocalUser localUser
	{
		 get { } //Length: 8
	}

	public static INearbyConnectionClient Nearby
	{
		 get { } //Length: 148
	}

	public ISavedGameClient SavedGame
	{
		 get { } //Length: 164
	}

	internal PlayGamesPlatform(IPlayGamesClient client) { }

	private PlayGamesPlatform() { }

	public static PlayGamesPlatform Activate() { }

	public void AddIdMapping(string fromId, string toId) { }

	public void AskForLoadFriendsResolution(Action<UIStatus> callback) { }

	public override void Authenticate(ILocalUser unused, Action<Boolean> callback) { }

	public void Authenticate(Action<SignInStatus> callback) { }

	public override void Authenticate(ILocalUser unused, Action<Boolean, String> callback) { }

	public override IAchievement CreateAchievement() { }

	public override ILeaderboard CreateLeaderboard() { }

	public static bool get_DebugLogEnabled() { }

	public IEventsClient get_Events() { }

	public static PlayGamesPlatform get_Instance() { }

	public override ILocalUser get_localUser() { }

	public static INearbyConnectionClient get_Nearby() { }

	public ISavedGameClient get_SavedGame() { }

	internal IUserProfile[] GetFriends() { }

	public void GetFriendsListVisibility(bool forceReload, Action<FriendsListVisibilityStatus> callback) { }

	public LoadFriendsStatus GetLastLoadFriendsStatus() { }

	public override bool GetLoading(ILeaderboard board) { }

	public void GetPlayerStats(Action<CommonStatusCodes, PlayerStats> callback) { }

	public string GetUserDisplayName() { }

	public string GetUserId() { }

	public string GetUserImageUrl() { }

	internal void HandleLoadingScores(PlayGamesLeaderboard board, LeaderboardScoreData scoreData, Action<Boolean> callback) { }

	public void IncrementAchievement(string achievementID, int steps, Action<Boolean> callback) { }

	public static void InitializeNearby(Action<INearbyConnectionClient> callback) { }

	private static void InvokeCallbackOnGameThread(Action<T> callback, T data) { }

	public bool IsAuthenticated() { }

	public override void LoadAchievementDescriptions(Action<IAchievementDescription[]> callback) { }

	public override void LoadAchievements(Action<IAchievement[]> callback) { }

	public override void LoadFriends(ILocalUser user, Action<Boolean> callback) { }

	public void LoadFriends(int pageSize, bool forceReload, Action<LoadFriendsStatus> callback) { }

	public void LoadMoreFriends(int pageSize, Action<LoadFriendsStatus> callback) { }

	public void LoadMoreScores(ScorePageToken token, int rowCount, Action<LeaderboardScoreData> callback) { }

	public override void LoadScores(string leaderboardId, Action<IScore[]> callback) { }

	public void LoadScores(string leaderboardId, LeaderboardStart start, int rowCount, LeaderboardCollection collection, LeaderboardTimeSpan timeSpan, Action<LeaderboardScoreData> callback) { }

	public override void LoadScores(ILeaderboard board, Action<Boolean> callback) { }

	public override void LoadUsers(String[] userIds, Action<IUserProfile[]> callback) { }

	public void ManuallyAuthenticate(Action<SignInStatus> callback) { }

	private string MapId(string id) { }

	internal static int progressToSteps(double progress, int totalSteps) { }

	public override void ReportProgress(string achievementID, double progress, Action<Boolean> callback) { }

	public void ReportScore(long score, string board, string metadata, Action<Boolean> callback) { }

	public override void ReportScore(long score, string board, Action<Boolean> callback) { }

	public void RequestServerSideAccess(bool forceRefreshToken, Action<String> callback) { }

	public void RevealAchievement(string achievementID, Action<Boolean> callback = null) { }

	public static void set_DebugLogEnabled(bool value) { }

	public void SetDefaultLeaderboardForUI(string lbid) { }

	public void SetStepsAtLeast(string achievementID, int steps, Action<Boolean> callback) { }

	public void ShowAchievementsUI(Action<UIStatus> callback) { }

	public override void ShowAchievementsUI() { }

	public void ShowCompareProfileWithAlternativeNameHintsUI(string userId, string otherPlayerInGameName, string currentPlayerInGameName, Action<UIStatus> callback) { }

	public void ShowLeaderboardUI(string leaderboardId, LeaderboardTimeSpan span, Action<UIStatus> callback) { }

	public void ShowLeaderboardUI(string leaderboardId, Action<UIStatus> callback) { }

	public void ShowLeaderboardUI(string leaderboardId) { }

	public override void ShowLeaderboardUI() { }

	private static Action<T> ToOnGameThread(Action<T> toConvert) { }

	public void UnlockAchievement(string achievementID, Action<Boolean> callback = null) { }

}

