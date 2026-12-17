namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class GuildCreateEditPopUp : BaseWindowWithData<GuildInfoWindowData>, IGuildWindow
{
	[CompilerGenerated]
	private struct <CreateGuildAsync>d__46 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GuildCreateEditPopUp <>4__this; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		private Awaiter<ValueTuple<NetworkGuildInfo, GuildJoinType>> <>u__1; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SaveAsync>d__47 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GuildCreateEditPopUp <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestGuildChatSetGuildLastEditTicks> <>u__2; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private TMP_Text titleText; //Field offset: 0x120
	[SerializeField]
	private InputPanel nameInput; //Field offset: 0x128
	[SerializeField]
	private TMP_Text nameMinCharactersText; //Field offset: 0x130
	[SerializeField]
	private TMP_Text nameText; //Field offset: 0x138
	[SerializeField]
	private InputPanel descriptionInput; //Field offset: 0x140
	[SerializeField]
	private GuildIcon icon; //Field offset: 0x148
	[SerializeField]
	private IconElementSelector iconBackSelector; //Field offset: 0x150
	[SerializeField]
	private IconElementSelector iconFrontSelector; //Field offset: 0x158
	[SerializeField]
	private TabsPanel typeTabs; //Field offset: 0x160
	[SerializeField]
	private TMP_Text rankText; //Field offset: 0x168
	[SerializeField]
	private SwapStateButton prevRankButton; //Field offset: 0x170
	[SerializeField]
	private SwapStateButton nextRankButton; //Field offset: 0x178
	[SerializeField]
	private TMP_Text languageText; //Field offset: 0x180
	[SerializeField]
	private TMP_Text createText; //Field offset: 0x188
	[SerializeField]
	private GameObject nameInputState; //Field offset: 0x190
	[SerializeField]
	private GameObject nameStaticState; //Field offset: 0x198
	[SerializeField]
	private GameObject nameCharactersLeftState; //Field offset: 0x1A0
	[SerializeField]
	private GameObject createState; //Field offset: 0x1A8
	[SerializeField]
	private GameObject saveState; //Field offset: 0x1B0
	[SerializeField]
	private RectTransform saveButtonRect; //Field offset: 0x1B8
	private IFeatureGuilds _featureGuilds; //Field offset: 0x1C0
	private IFeatureTimer _featureTimer; //Field offset: 0x1C8
	private IFeatureRank _featureRank; //Field offset: 0x1D0
	private NetworkGuildInfo _guildInfo; //Field offset: 0x1D8
	private int _rank; //Field offset: 0x1E0
	private int _minRank; //Field offset: 0x1E4
	private int _maxRank; //Field offset: 0x1E8
	private string _language; //Field offset: 0x1F0

	private bool IsCreate
	{
		private get { } //Length: 16
	}

	public virtual bool IsDataCanBeNull
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildCreateEditPopUp() { }

	[CompilerGenerated]
	private void <OnEditNameTap>b__42_0(string newName) { }

	[CompilerGenerated]
	private void <OnLanguageTap>b__41_0(string lang) { }

	[AsyncStateMachine(typeof(<CreateGuildAsync>d__46))]
	private UniTaskVoid CreateGuildAsync(CancellationToken token) { }

	private bool get_IsCreate() { }

	public virtual bool get_IsDataCanBeNull() { }

	public virtual WindowType get_WindowType() { }

	private void IconRefresh() { }

	private bool IsAnyGuildFieldChanged() { }

	private bool IsGuildInputValid(InputPanel inputPanel, TextInputType inputType) { }

	private void LanguageRefresh() { }

	public virtual void OnCreate() { }

	public void OnCreateTap() { }

	public void OnEditNameTap() { }

	private char OnGuildDescriptionValidate(string input, int charIndex, char addedChar) { }

	private char OnGuildNameValidate(string input, int charIndex, char addedChar) { }

	private void OnJoinLeaveGuild() { }

	public void OnLanguageTap() { }

	private void OnNameInputChanged() { }

	public void OnNextRankTap() { }

	protected virtual void OnOpen() { }

	public void OnPrevRankTap() { }

	public void OnSaveTap() { }

	private void RankRefresh() { }

	protected virtual void ResetWindow() { }

	[AsyncStateMachine(typeof(<SaveAsync>d__47))]
	private UniTaskVoid SaveAsync(CancellationToken token) { }

}

