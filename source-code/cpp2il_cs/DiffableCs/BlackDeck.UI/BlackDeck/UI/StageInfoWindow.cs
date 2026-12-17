namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class StageInfoWindow : BaseWindowWithData<PreBattleWindowData>, ITopPanelWindow
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass60_0
	{
		[Nullable(0)]
		public StageInfoWindow <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public Action action; //Field offset: 0x18
		[Nullable(0)]
		public IDeckCard leader; //Field offset: 0x20

		public <>c__DisplayClass60_0() { }

		internal void <TryPlay>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass63_0
	{
		[Nullable(0)]
		public StageInfoWindow <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public string place; //Field offset: 0x18

		public <>c__DisplayClass63_0() { }

		internal bool <StartBattle>b__1() { }

		internal IBaseWindow <StartBattle>g__OnShow|0() { }

	}

	[CompilerGenerated]
	private struct <ProceedToGame>d__62 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public StageInfoWindow <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28
		[Nullable(0)]
		private IConfigDungeonChapter <chapter>5__2; //Field offset: 0x38
		[Nullable(0)]
		private TowerStartBattleRequest <request>5__3; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<TowerStartBattleRequest> <>u__2; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetupScrollLater>d__80 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public StageInfoWindow <>4__this; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StartBattle>d__63 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public StageInfoWindow <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public string place; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TryPlay>d__60 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public StageInfoWindow <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public Action action; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string Localization = "Windows.StageInfo."; //Field offset: 0x0
	[SerializeField]
	[Space]
	private TopPanel topPanel; //Field offset: 0x120
	[SerializeField]
	[Space]
	private DecksPreBattlePanel decksPanel; //Field offset: 0x128
	[SerializeField]
	[Space]
	private TMP_Text titleText; //Field offset: 0x130
	[SerializeField]
	private TMP_Text playButtonText; //Field offset: 0x138
	[SerializeField]
	[Space]
	private EffectScroll scrollLoot; //Field offset: 0x140
	[SerializeField]
	private RectTransform scrollEnemyContent; //Field offset: 0x148
	[SerializeField]
	private GridLayoutGroup scrollEnemyGrid; //Field offset: 0x150
	[SerializeField]
	private EffectScroll scrollEnemy; //Field offset: 0x158
	[SerializeField]
	private TMP_Text enemyDeckText; //Field offset: 0x160
	[SerializeField]
	[Space]
	private GameObject starButton; //Field offset: 0x168
	[SerializeField]
	private RectTransform starButtonRect; //Field offset: 0x170
	[SerializeField]
	private StarController starController; //Field offset: 0x178
	[SerializeField]
	[Space]
	private ParticlePlay barLightFX; //Field offset: 0x180
	[SerializeField]
	[Space]
	private TMP_Text skipPanelText; //Field offset: 0x188
	[SerializeField]
	private RectTransform skipButtonRect; //Field offset: 0x190
	[SerializeField]
	[Space]
	private List<GameObject> skipButtonState; //Field offset: 0x198
	[SerializeField]
	[Space]
	private GameObject stateNoSubscription; //Field offset: 0x1A0
	[SerializeField]
	private GameObject stateSubscriptionLevel0; //Field offset: 0x1A8
	[SerializeField]
	private GameObject stateSubscriptionLevel1; //Field offset: 0x1B0
	[SerializeField]
	[Space]
	private GameObject debugInfoState; //Field offset: 0x1B8
	[SerializeField]
	private TMP_Text enemyPowerDebugInfo; //Field offset: 0x1C0
	private IFeaturePreBattleWindows _featurePreBattleWindows; //Field offset: 0x1C8
	private IFeatureEquipmentCollection _featureEquipmentCollection; //Field offset: 0x1D0
	private IFeatureSubscribe _subscribeFeature; //Field offset: 0x1D8
	private IFeatureResources _featureResources; //Field offset: 0x1E0
	private IFeatureApplication _featureApplication; //Field offset: 0x1E8
	private IFeatureCampaign _featureCampaign; //Field offset: 0x1F0
	private IFeatureDungeons _featureDungeons; //Field offset: 0x1F8
	private IFeatureTower _featureTower; //Field offset: 0x200
	private IFeaturePossibleLoot _featurePossibleLoot; //Field offset: 0x208
	private IFeatureAdInterstitial _featureAdInterstitial; //Field offset: 0x210
	private IFeatureAutoEquipDeck _featureAutoEquipDeck; //Field offset: 0x218
	private IFeatureTutorial _featureTutorial; //Field offset: 0x220
	private IFeatureOffers _featureOffers; //Field offset: 0x228
	private IFeatureDecks _featureDecks; //Field offset: 0x230
	private IFeatureRank _featureRank; //Field offset: 0x238
	private GameMode _gameModeType; //Field offset: 0x240
	private readonly List<LevelSelectLoot> _loots; //Field offset: 0x248
	private readonly List<StageInfoCardUI> _enemyCards; //Field offset: 0x250
	private UniTask _onPlayButtonClick; //Field offset: 0x258
	private UniTask _tryPlay; //Field offset: 0x268
	private bool _waitAdInterstitial; //Field offset: 0x278
	private bool _skipButtonState; //Field offset: 0x279

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public StageInfoWindow() { }

	[CompilerGenerated]
	private void <OnPlayButtonClick>b__59_0() { }

	[CompilerGenerated]
	private void <OnSkipActiveButtonClick>g__Action|57_0() { }

	private void AddCampaignEquipments(List<IDataModelItem> items) { }

	private void AddDungeonEquipments(List<IDataModelItem> items, string spriteName) { }

	protected virtual void AfterClose() { }

	protected virtual void AfterOpen() { }

	private void BaseEnemyDungeonDeck(List<IDeckCard> enemiesCards) { }

	private void CheckArtifactSlots(IDeckCard leader, Action action) { }

	private void Clear() { }

	public void ForceUpdate() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	private void LoadEnemyHiddenDeck(List<IDeckCard> enemiesCards) { }

	private void OnAfterInterstitial() { }

	private void OnAutoEquipDeckHandler(string changedDeckId) { }

	protected virtual void OnClose() { }

	public virtual void OnCreate() { }

	public void OnInfoButtonClick() { }

	protected virtual void OnOpen() { }

	public void OnPlayButtonClick() { }

	public void OnSkipActiveButtonClick() { }

	public void OnSkipDisableButtonClick() { }

	public void OnStarsButtonClick() { }

	public virtual void OnVisible() { }

	[AsyncStateMachine(typeof(<ProceedToGame>d__62))]
	private UniTask ProceedToGame(CancellationToken token) { }

	protected virtual void ResetWindow() { }

	private void SetStateSkipButton(bool state) { }

	private void Setup(GameMode gameModeType) { }

	private void SetupCampaign() { }

	private void SetupDungeon() { }

	private void SetupLootPanel() { }

	[AsyncStateMachine(typeof(<SetupScrollLater>d__80))]
	private UniTask SetupScrollLater(CancellationToken token) { }

	private void SetupTower() { }

	[AsyncStateMachine(typeof(<StartBattle>d__63))]
	private UniTask StartBattle(string place, CancellationToken token) { }

	private void SubscribeChanged() { }

	[AsyncStateMachine(typeof(<TryPlay>d__60))]
	private UniTask TryPlay(Action action) { }

	private void UpdateDebug() { }

	private void UpdateStateSkipButton() { }

}

