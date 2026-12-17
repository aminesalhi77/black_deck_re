namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class MapWindow : BaseWindowWithData<PreBattleWindowData>, ITopPanelWindow
{
	[CompilerGenerated]
	private struct <OpenBattlePuzzle>d__35 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public MapWindow <>4__this; //Field offset: 0x18
		[Nullable(0)]
		private BattlePuzzlePopup <battlePuzzlePopup>5__2; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string Localization = "Windows.Map."; //Field offset: 0x0
	[SerializeField]
	[Space]
	private TopPanel topPanel; //Field offset: 0x120
	[SerializeField]
	[Space]
	private TMP_Text windowLabel; //Field offset: 0x128
	[SerializeField]
	[Space]
	private GameObject backButton; //Field offset: 0x130
	[SerializeField]
	private GameObject homeButton; //Field offset: 0x138
	[SerializeField]
	[Space]
	private StarChestProgressPanel starChestProgressPanel; //Field offset: 0x140
	[SerializeField]
	private GameObject battlePuzzleButton; //Field offset: 0x148
	[SerializeField]
	[Space]
	private MapStageController campaignMap; //Field offset: 0x150
	[SerializeField]
	private MapStageController dungeonsMap; //Field offset: 0x158
	[SerializeField]
	[Space]
	private RectTransform towerButton; //Field offset: 0x160
	[SerializeField]
	private RectTransform dungeonFactionsButton; //Field offset: 0x168
	[SerializeField]
	[Space]
	private GrowthFundWidget growthFundWidget; //Field offset: 0x170
	private IFeaturePreBattleWindows _featurePreBattleWindows; //Field offset: 0x178
	private IFeatureTutorial _featureTutorial; //Field offset: 0x180
	private IFeatureCampaign _featureCampaign; //Field offset: 0x188
	private IFeatureDungeons _featureDungeons; //Field offset: 0x190
	private IFeatureMiniGames _featureMiniGames; //Field offset: 0x198
	private IFeatureAlerts _featureAlerts; //Field offset: 0x1A0
	private IFeatureTimer _featureTimer; //Field offset: 0x1A8
	private IFeatureOffers _featureOffers; //Field offset: 0x1B0
	private IFeatureApplication _featureApplication; //Field offset: 0x1B8
	private GameMode _gameModeType; //Field offset: 0x1C0
	private bool _isShowTower; //Field offset: 0x1C4
	private MapStageController _map; //Field offset: 0x1C8

	public Vector2 MapPosition
	{
		 get { } //Length: 52
	}

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public MapWindow() { }

	[CompilerGenerated]
	private void <OpenBattlePuzzle>g__BattlePopupStateChangedHandler|35_0() { }

	[CompilerGenerated]
	private void <TryShowCampaignEpisodeUnlocked>b__44_0() { }

	[CompilerGenerated]
	private void <TryShowCampaignEpisodeUnlocked>g__Action|44_1() { }

	protected virtual void AfterClose() { }

	protected virtual void AfterOpen() { }

	private void DataEventDungeonUnlockedHandler(IEventBase eventBase) { }

	private void EnterToWindow() { }

	public void ForceUpdate() { }

	public Vector2 get_MapPosition() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	public void OnBattlePuzzleButtonClick() { }

	public virtual void OnCreate() { }

	public void OnHomeButtonClock() { }

	protected virtual void OnOpen() { }

	public virtual void OnVisible() { }

	[AsyncStateMachine(typeof(<OpenBattlePuzzle>d__35))]
	private UniTask OpenBattlePuzzle() { }

	protected virtual void ResetWindow() { }

	private void ScrollCampaignMap(Vector2 position) { }

	private void ScrollDungeonMapToCenter(Vector2 position) { }

	private void ScrollToCenterAnimation(Vector2 position, float time, Action onComplete = null) { }

	private void Setup(GameMode gameModeType, bool isShowTower, Nullable<Vector2> mapPosition = null) { }

	private void SetupCampaign(Nullable<Vector2> mapPosition) { }

	private void SetupDungeons(Nullable<Vector2> mapPosition) { }

	private void ShowOffers() { }

	private void TryShowCampaignEpisodeUnlocked() { }

	private void UpdateBackButton() { }

	private void UpdateCampaign(int difficult) { }

	private void UpdateDungeons() { }

}

