namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class AutoGrindingSettingWindow : AnimationTopBarBaseWindow<AutoGrindingSettingWindowData>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public static Func<IBaseWindow> <>9__57_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(2)]
		internal IBaseWindow <OnContinueButtonClickAsync>b__57_0() { }

	}

	[CompilerGenerated]
	private struct <OnContinueButtonClickAsync>d__57 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public AutoGrindingSettingWindow <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<Int32> <>u__2; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private SubscribeButton subscribeButton; //Field offset: 0x140
	[SerializeField]
	[Space]
	private Toggle button1Status; //Field offset: 0x148
	[SerializeField]
	private Toggle button2Status; //Field offset: 0x150
	[SerializeField]
	private Toggle button3Status; //Field offset: 0x158
	[SerializeField]
	[Space]
	private List<GameObject> buttonRanksActive; //Field offset: 0x160
	[SerializeField]
	private List<GameObject> buttonRanksInactive; //Field offset: 0x168
	[SerializeField]
	[Space]
	private TMP_Text buttonPlayCost; //Field offset: 0x170
	[SerializeField]
	private TMP_Text countBattle; //Field offset: 0x178
	[SerializeField]
	private TMP_Text description; //Field offset: 0x180
	[SerializeField]
	[Space]
	private SwapStateButton minusButton; //Field offset: 0x188
	[SerializeField]
	private SwapStateButton plusButton; //Field offset: 0x190
	[SerializeField]
	private SwapStateButton playButton; //Field offset: 0x198
	[SerializeField]
	[Space]
	private GameObject buttonLoseBattleState; //Field offset: 0x1A0
	[SerializeField]
	private GameObject buttonMaxLevelState; //Field offset: 0x1A8
	[SerializeField]
	private GameObject buttonRestoreEnergyState; //Field offset: 0x1B0
	[SerializeField]
	private GameObject[] instantStates; //Field offset: 0x1B8
	[SerializeField]
	[Space]
	private CanvasGroup bottomPanel; //Field offset: 0x1C0
	[SerializeField]
	private GameObject subscriptionButton; //Field offset: 0x1C8
	[SerializeField]
	private GameObject shopStaminaState; //Field offset: 0x1D0
	private IFeatureAutoGrinding _featureAutoGrinding; //Field offset: 0x1D8
	private IFeatureResources _featureResources; //Field offset: 0x1E0
	private IFeatureMail _featureMail; //Field offset: 0x1E8
	private IFeatureAutoEquipDeck _featureAutoEquipDeck; //Field offset: 0x1F0
	private IFeatureSubscribe _featureSubscribe; //Field offset: 0x1F8
	private IFeaturePlayer _featurePlayer; //Field offset: 0x200
	private IFeatureDungeons _featureDungeons; //Field offset: 0x208
	private GameMode _gameModeType; //Field offset: 0x210
	private ResourceType _energyResourceType; //Field offset: 0x214
	private TopBarItem _topBarItem; //Field offset: 0x218
	private UniTask _onContinueTask; //Field offset: 0x220
	private bool _isInstantBattles; //Field offset: 0x230
	[Nullable(2)]
	private Tween _bottomPanelTween; //Field offset: 0x238
	private bool _prevAutoRefillStamina; //Field offset: 0x240

	public virtual bool IsDataCanBeNull
	{
		 get { } //Length: 8
	}

	private bool IsDungeonFactions
	{
		private get { } //Length: 232
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public AutoGrindingSettingWindow() { }

	[CompilerGenerated]
	private void <AnimationShow>b__44_0() { }

	protected virtual void AnimationHide(bool animated = true) { }

	protected virtual void AnimationShow(bool animated = true) { }

	public virtual bool get_IsDataCanBeNull() { }

	private bool get_IsDungeonFactions() { }

	public virtual WindowType get_WindowType() { }

	public void OnAutoRefillStaminaButtonClick() { }

	public virtual void OnBack() { }

	protected virtual void OnClose() { }

	public void OnContinueButtonClick() { }

	[AsyncStateMachine(typeof(<OnContinueButtonClickAsync>d__57))]
	private UniTask OnContinueButtonClickAsync(CancellationToken token) { }

	public virtual void OnCreate() { }

	public void OnEquipmentsRankButtonClick(int param) { }

	public void OnEquipmentsRankButtonMaxClick() { }

	public void OnMaxButtonClick() { }

	public void OnMinButtonClick() { }

	public void OnMinusButtonClick() { }

	protected virtual void OnOpen() { }

	public void OnPlusButtonClick() { }

	public void OnStopFightIfDefeatButtonClick() { }

	public void OnStopFightIfMaxLevelButtonClick() { }

	public void OnSubscriptionButtonClick() { }

	public virtual void OnVisible() { }

	protected virtual void ResetWindow() { }

	private void ShowNotEnoughStamina() { }

	public void ShowShop() { }

	private void UpdateButtonRanks() { }

	private void UpdateButtons() { }

	private void UpdateState() { }

	private void UpdateWindow() { }

}

