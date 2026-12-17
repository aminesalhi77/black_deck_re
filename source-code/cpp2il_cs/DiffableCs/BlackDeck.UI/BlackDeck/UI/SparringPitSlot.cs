namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SparringPitSlot : PoolElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<IDeckCard> <>9__42_0; //Field offset: 0x8
		[Nullable(0)]
		public static Action <>9__42_3; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<IDeckCard> <>9__42_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool <OnEquipTap>b__42_0(IDeckCard x) { }

		internal bool <OnEquipTap>b__42_2(IDeckCard x) { }

		internal void <OnEquipTap>b__42_3() { }

	}

	[CompilerGenerated]
	private struct <UpdateCardLayoutAsync>d__51 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public SparringPitSlot <>4__this; //Field offset: 0x10
		private Awaiter <>u__1; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const ResourceType ResType = 2; //Field offset: 0x0
	[SerializeField]
	private GameObject cardSlotAddState; //Field offset: 0x50
	[SerializeField]
	private GameObject cardSlotLockState; //Field offset: 0x58
	[SerializeField]
	private GameObject cardSlotCardState; //Field offset: 0x60
	[SerializeField]
	[Space]
	private GameObject actionButtonEmptyCardState; //Field offset: 0x68
	[SerializeField]
	private GameObject actionButtonSelectedCardState; //Field offset: 0x70
	[SerializeField]
	[Space]
	private GameObject actionButtonEmptyCardUnlockState; //Field offset: 0x78
	[SerializeField]
	private GameObject actionButtonEmptyCardUnlockPrevSlotState; //Field offset: 0x80
	[SerializeField]
	private GameObject actionButtonEmptyCardUpgradeState; //Field offset: 0x88
	[SerializeField]
	private GameObject actionButtonEmptyCardMaxSlotState; //Field offset: 0x90
	[SerializeField]
	[Space]
	private GameObject actionButtonSelectedCardTimerState; //Field offset: 0x98
	[SerializeField]
	private GameObject actionButtonSelectedCardLevelUpState; //Field offset: 0xA0
	[SerializeField]
	private GameObject actionButtonSelectedCardMaxCardState; //Field offset: 0xA8
	[SerializeField]
	[Space]
	private AdBubbleTimerReduce adBubbleTimerReduce; //Field offset: 0xB0
	[SerializeField]
	private GameObject adBubbleSpace; //Field offset: 0xB8
	[SerializeField]
	private LayoutGroup cardLayoutGroup; //Field offset: 0xC0
	[SerializeField]
	[Space]
	private DownloadImage cardImage; //Field offset: 0xC8
	[SerializeField]
	private TMP_Text cardProgressText; //Field offset: 0xD0
	[SerializeField]
	private ExpProgressPanel cardProgressSlider; //Field offset: 0xD8
	[SerializeField]
	[Space]
	private TMP_Text unlockPriceText; //Field offset: 0xE0
	[SerializeField]
	private TimerBarUI timerBar; //Field offset: 0xE8
	[SerializeField]
	[Space]
	private TMP_Text addStateLevelText; //Field offset: 0xF0
	[SerializeField]
	private TMP_Text addStateSpeedText; //Field offset: 0xF8
	[SerializeField]
	private TMP_Text cardStateLevelText; //Field offset: 0x100
	[SerializeField]
	private TMP_Text cardStateSpeedText; //Field offset: 0x108
	[SerializeField]
	private ParticlePlay upgradeEffect; //Field offset: 0x110
	private IFeatureSparringPit _featureSparringPit; //Field offset: 0x118
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x120
	private IFeatureCardLevelUp _featureCardLevelUp; //Field offset: 0x128
	private IFeatureAdRewards _featureAdRewards; //Field offset: 0x130
	private IFeatureTimer _featureTimer; //Field offset: 0x138
	private int _slotIndex; //Field offset: 0x140
	[Nullable(2)]
	private IDeckCard _deckCard; //Field offset: 0x148
	private bool _isActionButtonTimerState; //Field offset: 0x150
	private UniTask _upgradeSlot; //Field offset: 0x158
	private UniTask _cardLevelUpTask; //Field offset: 0x168
	private UniTask _adTimeReduceTask; //Field offset: 0x178

	public SparringPitSlot() { }

	[CompilerGenerated]
	private void <OnAdTimeReduceTap>b__44_0(bool isSuccess) { }

	[CompilerGenerated]
	private void <OnEquipTap>b__42_1(IDeckCard card) { }

	public void OnAdTimeReduceTap() { }

	private void OnCardLevelUp(IDataEventCardLevelUp eventLevelUp) { }

	public virtual void OnCreate() { }

	public void OnEquipTap() { }

	public void OnLevelUpTap() { }

	public void OnUnEquipTap() { }

	public void OnUnlockTap() { }

	public void OnUpgradeTap() { }

	public virtual void ResetElement() { }

	public void Setup(int slotIndex) { }

	private void TimerUpdated() { }

	private void UpdateCardLayout() { }

	[AsyncStateMachine(typeof(<UpdateCardLayoutAsync>d__51))]
	private UniTaskVoid UpdateCardLayoutAsync() { }

	public void UpdateInfo() { }

	public void UpdateUnlockPrice() { }

}

