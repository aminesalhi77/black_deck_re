namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class CardUpgradedWindow : AnimationTopBarBaseWindow<CardUpgradeWindowData>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<ICardDifference, Boolean> <>9__95_1; //Field offset: 0x8
		[Nullable(0)]
		public static Func<ICardDifference, Boolean> <>9__95_2; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <Setup>b__95_1(ICardDifference d) { }

		[NullableContext(0)]
		internal bool <Setup>b__95_2(ICardDifference d) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass100_0
	{
		[Nullable(0)]
		public CardUpgradedWindow <>4__this; //Field offset: 0x10
		public Vector3 scale; //Field offset: 0x18
		[Nullable(0)]
		public TweenCallback <>9__1; //Field offset: 0x28

		public <>c__DisplayClass100_0() { }

		internal void <OnCardFall>b__0() { }

		internal void <OnCardFall>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass98_0
	{
		[Nullable(0)]
		public ICardBase card; //Field offset: 0x10
		[Nullable(0)]
		public FlyingBase obj; //Field offset: 0x18
		[Nullable(0)]
		public CardUpgradedWindow <>4__this; //Field offset: 0x20

		public <>c__DisplayClass98_0() { }

		internal void <EffectCoroutine>b__4() { }

	}

	[CompilerGenerated]
	private sealed class <EffectCoroutine>d__98 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public CardUpgradedWindow <>4__this; //Field offset: 0x20
		private bool <isAnimation>5__2; //Field offset: 0x28
		[Nullable(0)]
		private Tween <animationTween>5__3; //Field offset: 0x30
		private int <flyingCards>5__4; //Field offset: 0x38
		private int <i>5__5; //Field offset: 0x3C

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <EffectCoroutine>d__98(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[NullableContext(0)]
	internal class CardUpgradeWindowData : WindowData
	{
		[Nullable(1)]
		public List<UpgradeWindowData> Upgrades; //Field offset: 0x10

		public CardUpgradeWindowData() { }

	}

	[Nullable(0)]
	internal class UpgradeWindowData : WindowData
	{
		public IDeckCard UpgradeDeckCard; //Field offset: 0x10
		public IDeckCard OldDeckCard; //Field offset: 0x18
		public IResourceItem ResourceItem; //Field offset: 0x20
		public List<ICardBase> Sacrificed; //Field offset: 0x28
		public UsedState State; //Field offset: 0x30
		public AbilitySlot AbilitySlot; //Field offset: 0x34

		public UpgradeWindowData() { }

	}

	[NullableContext(0)]
	internal class UsedStateColor
	{
		public UsedState state; //Field offset: 0x10
		public Color color; //Field offset: 0x14

		public UsedStateColor() { }

	}

	[Header("Unique")]
	[SerializeField]
	private TMP_Text titleText; //Field offset: 0x140
	[SerializeField]
	[Space]
	private CanvasGroup titleState; //Field offset: 0x148
	[SerializeField]
	private CanvasGroup skillTitleState; //Field offset: 0x150
	[SerializeField]
	private CanvasGroup converterTitleState; //Field offset: 0x158
	[SerializeField]
	private CanvasGroup cardState; //Field offset: 0x160
	[SerializeField]
	private CanvasGroup godCardState; //Field offset: 0x168
	[SerializeField]
	private CanvasGroup skillState; //Field offset: 0x170
	[SerializeField]
	private CanvasGroup lightState; //Field offset: 0x178
	[SerializeField]
	private CanvasGroup lightDownState; //Field offset: 0x180
	[SerializeField]
	private CanvasGroup cardLightState; //Field offset: 0x188
	[SerializeField]
	private CanvasGroup godCardLightState; //Field offset: 0x190
	[SerializeField]
	private CanvasGroup altarCardLightState; //Field offset: 0x198
	[SerializeField]
	private CanvasGroup skillLightState; //Field offset: 0x1A0
	[SerializeField]
	private DownloadImage cardImage; //Field offset: 0x1A8
	[SerializeField]
	private GodCard godCard; //Field offset: 0x1B0
	[SerializeField]
	[Space]
	private CanvasGroup fxDownGroup; //Field offset: 0x1B8
	[SerializeField]
	private CanvasGroup fxGroup; //Field offset: 0x1C0
	[SerializeField]
	private CanvasGroup cardGroup; //Field offset: 0x1C8
	[SerializeField]
	private CanvasGroup paramsGroup; //Field offset: 0x1D0
	[SerializeField]
	private RectTransform cardRoot; //Field offset: 0x1D8
	[SerializeField]
	private RectTransform flyingCardsParent; //Field offset: 0x1E0
	[SerializeField]
	private GameObject fxDownCardState; //Field offset: 0x1E8
	[SerializeField]
	private GameObject fxDownSkillState; //Field offset: 0x1F0
	[SerializeField]
	private ParticlePlay fxUp; //Field offset: 0x1F8
	[SerializeField]
	[Space]
	private GameObject traitState; //Field offset: 0x200
	[SerializeField]
	private GameObject textBarState; //Field offset: 0x208
	[SerializeField]
	private GameObject maxLevelParamState; //Field offset: 0x210
	[SerializeField]
	private GameObject levelParamState; //Field offset: 0x218
	[SerializeField]
	private GameObject strengthParamState; //Field offset: 0x220
	[SerializeField]
	private GameObject criticalChanceParamState; //Field offset: 0x228
	[SerializeField]
	private GameObject skillSlotState; //Field offset: 0x230
	[SerializeField]
	private GameObject artifactSlotState; //Field offset: 0x238
	[SerializeField]
	[Space]
	private GameObject defaultBackgroundState; //Field offset: 0x240
	[SerializeField]
	private GameObject traitityBackgroundState; //Field offset: 0x248
	[SerializeField]
	[Space]
	private RectTransform paramsRoot; //Field offset: 0x250
	[SerializeField]
	private TraitIcon traitIcon; //Field offset: 0x258
	[SerializeField]
	private UpgradeParamPanel maxLevelParamPanel; //Field offset: 0x260
	[SerializeField]
	private UpgradeParamPanel levelParamPanel; //Field offset: 0x268
	[SerializeField]
	private UpgradeParamPanel strengthParamPanel; //Field offset: 0x270
	[SerializeField]
	private UpgradeParamPanel criticalChanceParamPanel; //Field offset: 0x278
	[SerializeField]
	private UpgradeParamPanel antiCriticalChanceParamPanel; //Field offset: 0x280
	[SerializeField]
	private UpgradeParamPanel antiCriticalDamageParamPanel; //Field offset: 0x288
	[SerializeField]
	[Space]
	private StarsBigPanel starsBigPanel; //Field offset: 0x290
	[SerializeField]
	private SkillSlot skillSlot; //Field offset: 0x298
	[SerializeField]
	private TMP_Text skillTitleText; //Field offset: 0x2A0
	[SerializeField]
	private CanvasGroup cardStarsState; //Field offset: 0x2A8
	[SerializeField]
	private UsedStateColor[] colors; //Field offset: 0x2B0
	[SerializeField]
	private ParticleSystem[] coloredFXs; //Field offset: 0x2B8
	[SerializeField]
	private Image[] coloredImages; //Field offset: 0x2C0
	[SerializeField]
	[Space]
	private float cardEndPositionY; //Field offset: 0x2C8
	[SerializeField]
	private float cardTraitEndPositionY; //Field offset: 0x2CC
	[SerializeField]
	private float paramLayoutPositionY; //Field offset: 0x2D0
	[SerializeField]
	private float paramLayoutTraitPositionY; //Field offset: 0x2D4
	[SerializeField]
	[Space]
	private float paramsRootHeight; //Field offset: 0x2D8
	[SerializeField]
	private float paramsRootTraitHeight; //Field offset: 0x2DC
	[SerializeField]
	[Space]
	private RectTransform flyCardStartPosition; //Field offset: 0x2E0
	[SerializeField]
	private DefaultButton okButton; //Field offset: 0x2E8
	[SerializeField]
	[Space]
	private GameObject skillRarityPanel; //Field offset: 0x2F0
	[SerializeField]
	private RarityLabelPanel skillRarityLabelPanel; //Field offset: 0x2F8
	[SerializeField]
	[Space]
	private GodStars godStars; //Field offset: 0x300
	[SerializeField]
	private CardClassBackground cardClassBackground; //Field offset: 0x308
	[SerializeField]
	[Space]
	private CanvasGroup fxConverterGroup; //Field offset: 0x310
	[SerializeField]
	private RectTransform iconRect; //Field offset: 0x318
	[SerializeField]
	private GameObject lightArrowState; //Field offset: 0x320
	[SerializeField]
	private ConverterPanel converterPanel; //Field offset: 0x328
	[SerializeField]
	private GameObject converterLayoutState; //Field offset: 0x330
	private IFeatureCardComparison _featureCardComparison; //Field offset: 0x338
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x340
	private IFeatureCardConverter _featureCardConverter; //Field offset: 0x348
	private IFeatureGods _featureGods; //Field offset: 0x350
	private IFeatureTutorial _featureTutorial; //Field offset: 0x358
	[Nullable(2)]
	private IDeckCard _oldCard; //Field offset: 0x360
	[Nullable(2)]
	private IDeckCard _deckCard; //Field offset: 0x368
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private List<ICardBase> _sacrificed; //Field offset: 0x370
	[Nullable(2)]
	private IResourceItem _resourceItem; //Field offset: 0x378
	private UsedState _state; //Field offset: 0x380
	private bool _isVisible; //Field offset: 0x384
	private bool _isSkip; //Field offset: 0x385
	private Tween _highlightTween; //Field offset: 0x388
	private Tween _highlightDownTween; //Field offset: 0x390
	private int _cardsCount; //Field offset: 0x398
	private bool _canProcessAfterAnimations; //Field offset: 0x39C
	private readonly List<PoolElement> _skillUpgradeParams; //Field offset: 0x3A0
	private Queue<UpgradeWindowData> _upgradeQueue; //Field offset: 0x3A8
	private readonly int _maxFlyingCards; //Field offset: 0x3B0
	private readonly Vector3 _cardRootTraitScale; //Field offset: 0x3B4

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public CardUpgradedWindow() { }

	[CompilerGenerated]
	private void <EffectCoroutine>b__98_0() { }

	[CompilerGenerated]
	private void <EffectCoroutine>b__98_1() { }

	[CompilerGenerated]
	private void <EffectCoroutine>b__98_2() { }

	[CompilerGenerated]
	private bool <EffectCoroutine>b__98_3() { }

	[CompilerGenerated]
	private void <EffectCoroutine>b__98_5() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <Setup>b__95_0(UsedStateColor c) { }

	protected virtual void AfterClose() { }

	protected virtual void AfterOpen() { }

	private void CreateGodsSkillUpgradePanel(IDeckCard deckCard, AbilitySlot slot) { }

	private void CreateSkillUpgradePanel(IDeckCard deckCard, AbilitySlot slot) { }

	[IteratorStateMachine(typeof(<EffectCoroutine>d__98))]
	private IEnumerator EffectCoroutine() { }

	public virtual WindowType get_WindowType() { }

	private Vector3 GetCardRootScale() { }

	private void LateUpdate() { }

	private void OnCardDestroyed(string id) { }

	private void OnCardFall() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	private void PlayNextUpgrade() { }

	private void Reset() { }

	protected virtual void ResetWindow() { }

	private void SetColor(Color color) { }

	private void Setup(IDeckCard deckCard, IDeckCard oldCard, IResourceItem resourceItem, List<ICardBase> sacrificed, UsedState state, AbilitySlot abilitySlot = 0) { }

	private void SetupStatParam(BigNumber oldStat, BigNumber newStat, UpgradeParamPanel statParam, string format) { }

}

