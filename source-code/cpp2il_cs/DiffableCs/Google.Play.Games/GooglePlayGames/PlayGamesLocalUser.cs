namespace GooglePlayGames;

[Nullable(0)]
[NullableContext(1)]
public class PlayGamesLocalUser : PlayGamesUserProfile, ILocalUser, IUserProfile
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		[Nullable(0)]
		public PlayGamesLocalUser <>4__this; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Action<CommonStatusCodes, PlayerStats> callback; //Field offset: 0x18

		public <>c__DisplayClass22_0() { }

		internal void <GetStats>b__0(CommonStatusCodes rc, PlayerStats stats) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		[Nullable(0)]
		public Action<Boolean> callback; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal void <Authenticate>b__0(SignInStatus status) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Action<Boolean, String> callback; //Field offset: 0x10

		public <>c__DisplayClass4_0() { }

		internal void <Authenticate>b__0(SignInStatus status) { }

	}

	internal PlayGamesPlatform mPlatform; //Field offset: 0x38
	private PlayerStats mStats; //Field offset: 0x40

	public override bool authenticated
	{
		 get { } //Length: 24
	}

	public string AvatarURL
	{
		 get { } //Length: 196
	}

	public override IUserProfile[] friends
	{
		 get { } //Length: 24
	}

	public override string id
	{
		 get { } //Length: 196
	}

	public override bool isFriend
	{
		 get { } //Length: 8
	}

	public override UserState state
	{
		 get { } //Length: 8
	}

	public override bool underage
	{
		 get { } //Length: 8
	}

	public override string userName
	{
		 get { } //Length: 196
	}

	internal PlayGamesLocalUser(PlayGamesPlatform plaf) { }

	public override void Authenticate(Action<Boolean> callback) { }

	public override void Authenticate(Action<Boolean, String> callback) { }

	public override bool get_authenticated() { }

	public string get_AvatarURL() { }

	public override IUserProfile[] get_friends() { }

	public override string get_id() { }

	public override bool get_isFriend() { }

	public override UserState get_state() { }

	public override bool get_underage() { }

	public override string get_userName() { }

	public void GetStats(Action<CommonStatusCodes, PlayerStats> callback) { }

	public override void LoadFriends(Action<Boolean> callback) { }

}

