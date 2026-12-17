namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class AccountTabContent : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IAvatarConfig, Int32> <>9__29_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <CreateAvatarGroup>b__29_1(IAvatarConfig a) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass29_0
	{
		public DateTime time; //Field offset: 0x10

		public <>c__DisplayClass29_0() { }

		[NullableContext(0)]
		internal bool <CreateAvatarGroup>b__0(IAvatarConfig c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass33_0
	{
		public int oldIndex; //Field offset: 0x10
		public int newIndex; //Field offset: 0x14

		public <>c__DisplayClass33_0() { }

		internal void <OnAvatarClicked>b__0(DataRequestChangeAvatarIndex r) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass35_0
	{
		private struct <<OnEditButtonClicked>b__1>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public DataRequestChangePlayerName r; //Field offset: 0x18
			[Nullable(0)]
			public <>c__DisplayClass35_0 <>4__this; //Field offset: 0x20
			[Nullable(0)]
			private Awaiter<NetworkRequestBase2<NetworkResultEmpty>> <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		[Nullable(0)]
		public string resultName; //Field offset: 0x10
		[Nullable(0)]
		public AccountTabContent <>4__this; //Field offset: 0x18

		public <>c__DisplayClass35_0() { }

		[AsyncStateMachine(typeof(<<OnEditButtonClicked>b__1>d))]
		[NullableContext(0)]
		internal UniTask <OnEditButtonClicked>b__1(DataRequestChangePlayerName r) { }

	}

	[SerializeField]
	private CanvasGroup canvasGroup; //Field offset: 0x30
	[SerializeField]
	[Space]
	private TMP_Text rankValue; //Field offset: 0x38
	[SerializeField]
	private TMP_Text experienceValue; //Field offset: 0x40
	[SerializeField]
	private TMP_Text nameText; //Field offset: 0x48
	[SerializeField]
	private EffectGradientText goldenNameEffect; //Field offset: 0x50
	[SerializeField]
	[Space]
	private Slider expSlider; //Field offset: 0x58
	[SerializeField]
	private DownloadImage playerAvatar; //Field offset: 0x60
	[SerializeField]
	private Transform avatarsRoot; //Field offset: 0x68
	[SerializeField]
	private GameObject editBtnGo; //Field offset: 0x70
	[SerializeField]
	private GameObject editNotification; //Field offset: 0x78
	[SerializeField]
	private EffectScroll avatarsScroll; //Field offset: 0x80
	[SerializeField]
	private GuildIconName guildIconName; //Field offset: 0x88
	private IFeatureGuilds _featureGuilds; //Field offset: 0x90
	private IFeatureSubscribe _featureSubscribe; //Field offset: 0x98
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0xA0
	private readonly List<AccountAvatar> _avatarsList; //Field offset: 0xA8
	private readonly List<AccountAvatarsGroup> _avatarsGroupList; //Field offset: 0xB0
	private readonly HashSet<Int32> _availableAvatars; //Field offset: 0xB8
	private AccountAvatar _currentAvatar; //Field offset: 0xC0
	private bool _avatarChanged; //Field offset: 0xC8

	public AccountTabContent() { }

	[CompilerGenerated]
	private void <OnEditButtonClicked>b__35_0(string resultName) { }

	private void AddAvailableAvatars(IEnumerable<Int32> avatarsIds) { }

	private void AddAvatars(IEnumerable<AccountAvatar> avatars) { }

	public void Close() { }

	private void CreateAvatarGroup(IAvatarGroup group) { }

	private AccountAvatar GetAvatarById(int id) { }

	private bool IsAvatarActive(int avatarId) { }

	private void OnAvatarClicked(int newIndex) { }

	public virtual void OnCreate() { }

	public void OnEditButtonClicked() { }

	public virtual void ResetElement() { }

	private void SetExperience(string exp) { }

	private void SetRank(string rank) { }

	private void Setup(IDataPlayer dataPlayer) { }

	public void Setup() { }

	private void SetupAvatars(bool isBetaTest) { }

	private void UpdateNotification() { }

}

