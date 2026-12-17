namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class UpgradeCardAfterBattleUI : PoolElement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		[Nullable(0)]
		public UpgradeCardAfterBattleUI <>4__this; //Field offset: 0x10
		public float valueEnd; //Field offset: 0x18

		public <>c__DisplayClass23_0() { }

		internal void <PlayAnimations>g__Action|0() { }

	}

	[CompilerGenerated]
	private struct <PlayAnimations>d__23 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public UpgradeCardAfterBattleUI <>4__this; //Field offset: 0x18
		public float delay; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		private <>c__DisplayClass23_0 <>8__1; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[NullableContext(0)]
	internal enum BackgroundColor
	{
		Gray = 0,
		Brown = 1,
	}

	private static readonly Color Yellow; //Field offset: 0x0
	[SerializeField]
	private Image backgroundImage; //Field offset: 0x50
	[SerializeField]
	private DownloadImage cardImage; //Field offset: 0x58
	[SerializeField]
	private PanelCardRarity panelCardRarity; //Field offset: 0x60
	[SerializeField]
	[Space]
	private TMP_Text expText; //Field offset: 0x68
	[SerializeField]
	[Space]
	private StarsPanel starsPanel; //Field offset: 0x70
	[SerializeField]
	private TMP_Text levelText; //Field offset: 0x78
	[SerializeField]
	[Space]
	private Slider levelProgressSlider; //Field offset: 0x80
	[SerializeField]
	[Space]
	private TMP_Text levelUpText; //Field offset: 0x88
	[SerializeField]
	private ParticlePlay levelUpFX; //Field offset: 0x90
	[SerializeField]
	[Space]
	private List<Sprite> sprites; //Field offset: 0x98
	[SerializeField]
	[Space]
	private Image progressBarImage; //Field offset: 0xA0
	[SerializeField]
	private Sprite progressBarBaseSprite; //Field offset: 0xA8
	[SerializeField]
	private Sprite progressBarBoostSprite; //Field offset: 0xB0
	private ICardLevelProgress _cardLevelProgress; //Field offset: 0xB8
	private IDeckCard _deckCard; //Field offset: 0xC0
	[Nullable(2)]
	private Tween _levelProgressSliderTween; //Field offset: 0xC8
	private bool _isSetUp; //Field offset: 0xD0
	private int _cardRank; //Field offset: 0xD4
	private int _maxLevel; //Field offset: 0xD8

	private static UpgradeCardAfterBattleUI() { }

	public UpgradeCardAfterBattleUI() { }

	public void OnButtonClick() { }

	[ContextMenu("PlayAnimations")]
	public void PlayAnimations() { }

	[AsyncStateMachine(typeof(<PlayAnimations>d__23))]
	public UniTask PlayAnimations(float delay, CancellationToken token) { }

	private void PlayAnimationsFX() { }

	public virtual void ResetElement() { }

	public void Setup(IDeckCard deckCard, ICardLevelProgress cardProgress, BackgroundColor color = 0) { }

}

