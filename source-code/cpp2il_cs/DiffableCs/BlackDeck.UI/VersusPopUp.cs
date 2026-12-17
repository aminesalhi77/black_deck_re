//Type is in global namespace

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class VersusPopUp : AnimationBaseWindow<VersusPopUpControllerWindowData>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<BigNumber, IBattleCard, BigNumber> <>9__34_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<BigNumber, IBattleCard, BigNumber> <>9__34_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IBattleCard, Boolean> <>9__35_0; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IBattleCard, Boolean> <>9__36_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal BigNumber <Setup>b__34_0(BigNumber current, IBattleCard c) { }

		internal BigNumber <Setup>b__34_1(BigNumber current, IBattleCard c) { }

		[NullableContext(0)]
		internal bool <Setup>b__36_0(IBattleCard c) { }

		[NullableContext(0)]
		internal bool <SetupAltar>b__35_0(IBattleCard c) { }

	}

	public static bool IsComplete; //Field offset: 0x0
	[Header("Rect")]
	[SerializeField]
	private RectTransform VSRect; //Field offset: 0x130
	[SerializeField]
	[Space]
	private RectTransform cardPosUp; //Field offset: 0x138
	[SerializeField]
	private RectTransform cardPosDown; //Field offset: 0x140
	[Header("Canvas")]
	[SerializeField]
	private CanvasGroup lineCanvas; //Field offset: 0x148
	[SerializeField]
	private CanvasGroup VSCanvas; //Field offset: 0x150
	[SerializeField]
	private CanvasGroup VSLightCanvas; //Field offset: 0x158
	[SerializeField]
	private CanvasGroup LineLightCanvas; //Field offset: 0x160
	[SerializeField]
	[Space]
	private CanvasGroup ui; //Field offset: 0x168
	[SerializeField]
	private CanvasGroup main; //Field offset: 0x170
	[Header("FX")]
	[SerializeField]
	private ParticlePlay VSLight; //Field offset: 0x178
	[SerializeField]
	private ParticlePlay LineLight; //Field offset: 0x180
	[Header("Text")]
	[SerializeField]
	private TextMeshProUGUI deckPowerUpText; //Field offset: 0x188
	[SerializeField]
	private TextMeshProUGUI deckPowerDownText; //Field offset: 0x190
	[SerializeField]
	[Space]
	private TextMeshProUGUI deckPowerUpCountText; //Field offset: 0x198
	[SerializeField]
	private TextMeshProUGUI deckPowerDownCountText; //Field offset: 0x1A0
	[SerializeField]
	[Space]
	private LeaderboardRankPanel panelEnemy; //Field offset: 0x1A8
	[SerializeField]
	private LeaderboardRankPanel panelPlayer; //Field offset: 0x1B0
	private IFeatureBattle _featureBattle; //Field offset: 0x1B8
	private IFeatureArena _featureArena; //Field offset: 0x1C0
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x1C8
	private IFeatureApplication _featureApplication; //Field offset: 0x1D0
	private bool _isFightWithoutPlayer; //Field offset: 0x1D8
	private IBattleCard _cardEnemy; //Field offset: 0x1E0
	private IBattleCard _cardAlly; //Field offset: 0x1E8
	private BattleCardUI _cardEnemyCardUI; //Field offset: 0x1F0
	private BattleCardUI _cardAllyCardUI; //Field offset: 0x1F8
	private IDataModelArenaPlayer _enemySelected; //Field offset: 0x200

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public VersusPopUp() { }

	[CompilerGenerated]
	private void <PlayAnimation>b__37_6() { }

	[CompilerGenerated]
	private void <PlayAnimation>g__Action1|37_0() { }

	[CompilerGenerated]
	private void <PlayAnimation>g__Action2|37_1() { }

	[CompilerGenerated]
	private void <PlayAnimation>g__Action3|37_2() { }

	[CompilerGenerated]
	private void <PlayAnimation>g__Action4|37_3() { }

	[CompilerGenerated]
	private void <PlayAnimation>g__Action5|37_4() { }

	[CompilerGenerated]
	private void <PlayAnimation>g__Action6|37_5() { }

	private void AddAltarCardAnimation(BattleCardUI cardUI, Vector3 position) { }

	private void AnimationVS() { }

	private void FullReset() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnBack() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	protected virtual void PlayAnimation() { }

	protected virtual void ResetWindow() { }

	private ValueTuple<BattleCardUI, IBattleCard> Setup(IReadOnlyList<IBattleCard> cards, RectTransform cardPos) { }

	private void Setup() { }

	private ValueTuple<BattleCardUI, IBattleCard> SetupAltar(IReadOnlyList<IBattleCard> cards, RectTransform cardPos) { }

}

