namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class NotEnoughWindows : AnimationTopBarBaseWindow<NotEnoughWindowData>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass57_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyList<IDataModelItem> loots; //Field offset: 0x10
		[Nullable(0)]
		public NotEnoughWindows <>4__this; //Field offset: 0x18

		public <>c__DisplayClass57_0() { }

		internal void <ByStaminaPack>b__0() { }

	}

	[CompilerGenerated]
	private struct <Purchase>d__50 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public int cost; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataPurchaseTowerStaminaRequest> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[NullableContext(0)]
	internal enum NotEnoughWindowType
	{
		None = 0,
		Stamina = 1,
		ArenaStamina = 2,
		TowerStamina = 3,
	}

	[NullableContext(0)]
	private sealed class TimeSpanMessage : MulticastDelegate
	{

		public TimeSpanMessage(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

		public override TimeSpan EndInvoke(IAsyncResult result) { }

		public override TimeSpan Invoke() { }

	}

	private const string Localization = "Windows.NotEnough."; //Field offset: 0x0
	[SerializeField]
	[Space]
	private TextMeshProUGUI labelText; //Field offset: 0x140
	[SerializeField]
	private TextMeshProUGUI bodyText; //Field offset: 0x148
	[SerializeField]
	private TextMeshProUGUI barText; //Field offset: 0x150
	[SerializeField]
	[Space]
	private TimerBarUI timer; //Field offset: 0x158
	[SerializeField]
	[Space]
	private DownloadImage icon; //Field offset: 0x160
	[SerializeField]
	private TMP_Text counterLabel; //Field offset: 0x168
	[SerializeField]
	[Space]
	private GameObject blueButton; //Field offset: 0x170
	[SerializeField]
	private GameObject blueButtonTextState; //Field offset: 0x178
	[SerializeField]
	private GameObject blueButtonAdRewardTextState; //Field offset: 0x180
	[SerializeField]
	private TextMeshProUGUI blueButtonText; //Field offset: 0x188
	[SerializeField]
	private TextMeshProUGUI blueButtonAdRewardText; //Field offset: 0x190
	[SerializeField]
	private GameObject greenButton; //Field offset: 0x198
	[SerializeField]
	private TextMeshProUGUI greenButtonText; //Field offset: 0x1A0
	[SerializeField]
	private GameObject offerButton; //Field offset: 0x1A8
	[SerializeField]
	private TextMeshProUGUI offerButtonText; //Field offset: 0x1B0
	[SerializeField]
	private TextMeshProUGUI saleLabel; //Field offset: 0x1B8
	[SerializeField]
	private GameObject adRewardLabel; //Field offset: 0x1C0
	[SerializeField]
	private GameObject adSkipTicketLabel; //Field offset: 0x1C8
	private Action _actionBlueButton; //Field offset: 0x1D0
	private Action _actionGreenButton; //Field offset: 0x1D8
	private TimeSpanMessage _timeSpanMessage; //Field offset: 0x1E0
	private TimeSpan _time; //Field offset: 0x1E8
	private int _cost; //Field offset: 0x1F0
	private int _resourceNeeded; //Field offset: 0x1F4
	private int _notEnoughResource; //Field offset: 0x1F8
	private ResourceType _resourceType; //Field offset: 0x1FC
	private NotEnoughWindowType _notEnoughWindowType; //Field offset: 0x200
	private IFeatureTimer _featureTimer; //Field offset: 0x208
	private IFeatureAdRewards _featureAdRewards; //Field offset: 0x210
	private IFeatureApplication _featureApplication; //Field offset: 0x218
	private IFeatureSubscribe _featureSubscribe; //Field offset: 0x220
	private IFeatureShopPacks _featureShopPacks; //Field offset: 0x228
	private IFeatureArena _featureArena; //Field offset: 0x230
	private DataFeatureResources _dataFeatureResources; //Field offset: 0x238
	private Vector3 _blueButtonPosition; //Field offset: 0x240
	private Vector3 _greenButtonPosition; //Field offset: 0x24C

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public NotEnoughWindows() { }

	[CompilerGenerated]
	private TimeSpan <SetupArenaStamina>b__47_0() { }

	[CompilerGenerated]
	private void <SetupArenaStamina>b__47_1() { }

	[CompilerGenerated]
	private void <SetupArenaStamina>b__47_2() { }

	[CompilerGenerated]
	private void <SetupArenaStamina>b__47_3() { }

	[CompilerGenerated]
	private TimeSpan <SetupStamina>b__46_0() { }

	[CompilerGenerated]
	private void <SetupStamina>b__46_1() { }

	[CompilerGenerated]
	private void <SetupStamina>b__46_2() { }

	[CompilerGenerated]
	private TimeSpan <SetupTowerStamina>b__48_0() { }

	[CompilerGenerated]
	private void <SetupTowerStamina>b__48_1() { }

	private void ByStaminaPack(string packId) { }

	public virtual WindowType get_WindowType() { }

	private int GetShopPackLootAmount(string packId) { }

	private void OnAdRewardsNotEnoughShowed(int refillAmount) { }

	public void OnBlueButtonClick() { }

	public virtual void OnCreate() { }

	public void OnGreenButtonClick() { }

	public void OnOfferButtonClick() { }

	protected virtual void OnOpen() { }

	[AsyncStateMachine(typeof(<Purchase>d__50))]
	private static UniTask Purchase(int cost, CancellationToken token) { }

	protected virtual void ResetWindow() { }

	private void SetBlueButtonAdRewardTextState(bool isState) { }

	private void SetOfferButton() { }

	private void Setup(NotEnoughWindowType notEnoughWindowType, int resourceNeeded) { }

	private void SetupArenaStamina() { }

	private void SetupStamina() { }

	private void SetupText(string cost) { }

	private void SetupTowerStamina() { }

	private void UpdateAdRewardIcon() { }

	private void UpdateWindow() { }

}

