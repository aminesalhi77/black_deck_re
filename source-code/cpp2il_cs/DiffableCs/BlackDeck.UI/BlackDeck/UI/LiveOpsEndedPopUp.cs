namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class LiveOpsEndedPopUp : BaseWindowWithData<LiveOpsWindowData>
{
	[CompilerGenerated]
	private struct <ClaimRewardsAsync>d__30 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public LiveOpsEndedPopUp <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public string eventId; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <HideAsync>d__25 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public LiveOpsEndedPopUp <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public string eventId; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		public bool animated; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnClaimButtonTapAsync>d__29 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public LiveOpsEndedPopUp <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const float AnimationDuration = 0.5; //Field offset: 0x0
	[SerializeField]
	[Space]
	private DownloadImage bannerImage; //Field offset: 0x120
	[SerializeField]
	[Space]
	private TMP_Text labelText; //Field offset: 0x128
	[SerializeField]
	private TMP_Text infoLabelText; //Field offset: 0x130
	[SerializeField]
	private TMP_Text infoText; //Field offset: 0x138
	[SerializeField]
	private TMP_Text leaderboardPlaceText; //Field offset: 0x140
	[SerializeField]
	[Space]
	private LootPanel lootPanel; //Field offset: 0x148
	[SerializeField]
	private GameObject claimButtonState; //Field offset: 0x150
	[SerializeField]
	private GameObject leaderboardButtonState; //Field offset: 0x158
	[SerializeField]
	private GameObject leaderboardPlaceState; //Field offset: 0x160
	[SerializeField]
	private RectTransform claimTransform; //Field offset: 0x168
	[SerializeField]
	private RectTransform leaderboardButtonTransform; //Field offset: 0x170
	[SerializeField]
	private LayoutElement leaderboardButtonLayoutElement; //Field offset: 0x178
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0x180
	private IConfigLiveOpsEvent _liveOpsConfig; //Field offset: 0x188
	private IFeatureBattlePass _featureBattlePass; //Field offset: 0x190
	private IReadOnlyList<IDataModelItem> _loot; //Field offset: 0x198
	private bool _isClaimState; //Field offset: 0x1A0
	private bool _isOpen; //Field offset: 0x1A1

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public LiveOpsEndedPopUp() { }

	[CompilerGenerated]
	[DebuggerHidden]
	private void <>n__0(bool animated) { }

	[AsyncStateMachine(typeof(<ClaimRewardsAsync>d__30))]
	private UniTask ClaimRewardsAsync(string eventId, CancellationToken token) { }

	public virtual WindowType get_WindowType() { }

	public virtual void Hide(bool animated = true) { }

	[AsyncStateMachine(typeof(<HideAsync>d__25))]
	private UniTask HideAsync(bool animated, string eventId, CancellationToken token) { }

	public virtual void OnBack() { }

	public void OnClaimButtonTap() { }

	[AsyncStateMachine(typeof(<OnClaimButtonTapAsync>d__29))]
	private UniTask OnClaimButtonTapAsync(CancellationToken token) { }

	public virtual void OnCreate() { }

	public void OnLeaderboardButtonTap() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

	private void SetLoot(IReadOnlyList<IDataModelItem> loot) { }

	private void StartAnimation() { }

	private void UpdateInfo() { }

}

