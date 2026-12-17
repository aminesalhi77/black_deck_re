namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class LiveOpsSeasonPanel : LiveOpsBasePanel
{
	private const string orderLocalizationKey = "Windows.Event.{0}.OrderedText"; //Field offset: 0x0
	private const string titleLocalizationKey = "Windows.Event.{0}.Title"; //Field offset: 0x0
	[SerializeField]
	private RectTransform content; //Field offset: 0xB0
	[SerializeField]
	private RectTransform header; //Field offset: 0xB8
	[SerializeField]
	private float headerLockOffset; //Field offset: 0xC0
	[SerializeField]
	[Space]
	private TimerBarUI timerBar; //Field offset: 0xC8
	[SerializeField]
	private SeasonCardsPanel seasonCardsPanel; //Field offset: 0xD0
	[SerializeField]
	private Transform seasonParticlesParent; //Field offset: 0xD8
	[SerializeField]
	private Image seasonBackLightImage; //Field offset: 0xE0
	[SerializeField]
	private TMP_Text seasonTitleText; //Field offset: 0xE8
	[SerializeField]
	private TMP_Text seasonOrderText; //Field offset: 0xF0
	[SerializeField]
	[Space]
	private TrophyRoadLevelBar trophyRoadLevelBar; //Field offset: 0xF8
	[SerializeField]
	private Image trophyRoadPanelImage; //Field offset: 0x100
	[SerializeField]
	private Image trophyRoadPatternImage; //Field offset: 0x108
	[SerializeField]
	private Image trophyRoadLightImage; //Field offset: 0x110
	[SerializeField]
	private ParticleSystem trophyRoadParticles; //Field offset: 0x118
	[SerializeField]
	private Alert trophyRoadAlert; //Field offset: 0x120
	[SerializeField]
	[Space]
	private GameObject battlePassButtonState; //Field offset: 0x128
	[SerializeField]
	private DownloadImage battlePassButtonImage; //Field offset: 0x130
	[SerializeField]
	[Space]
	private GameObject summonButtonState; //Field offset: 0x138
	[SerializeField]
	private DownloadImage summonButtonImage; //Field offset: 0x140
	[SerializeField]
	private Alert summonAlert; //Field offset: 0x148
	private Vector2 _headerAnchoredPosition; //Field offset: 0x150
	[Nullable(new IL2CPP_TYPE_U1[] {0, 2, 2})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"target", "fallback"})]
	private ValueTuple<RemoteParticles, RemoteParticles> _seasonParticles; //Field offset: 0x158
	private IAssets _assets; //Field offset: 0x168
	private ILocalization _localization; //Field offset: 0x170
	[Nullable(2)]
	private IConfigLiveOpsEvent _seasonEventConfig; //Field offset: 0x178
	[Nullable(2)]
	private IConfigLiveOpsEvent _battlePassEventConfig; //Field offset: 0x180
	[Nullable(2)]
	private IConfigLiveOpsEvent _summonEventConfig; //Field offset: 0x188
	[Nullable(2)]
	private IConfigLiveOpsEvent _trophyRoadConfig; //Field offset: 0x190
	private IFeatureTrophyRoad _featureTrophyRoad; //Field offset: 0x198
	private IFeatureSeason _featureSeason; //Field offset: 0x1A0
	private IFeatureTimer _featureTimer; //Field offset: 0x1A8

	public LiveOpsSeasonPanel() { }

	public virtual bool CanBeClosed() { }

	private bool IsSeasonEventsWithNoPanelAvailable() { }

	private bool IsSeasonUnlockedAndActive() { }

	public void OnBattlePassButtonClicked() { }

	public virtual void OnCreate() { }

	public void OnInfoButtonClicked() { }

	public void OnSeasonSummonButtonClicked() { }

	private void OnTimerUpdated() { }

	public void OnTrophyRoadButtonClicked() { }

	public virtual void ResetElement() { }

	private void SetupBattlePass(string id, LiveOpsStatus status) { }

	public virtual void SetupEvents(IConfigLiveOpsGroup eventGroup) { }

	private void SetupSeason(string id, LiveOpsStatus status) { }

	private void SetupSeasonGraphic(IConfigSeason config) { }

	private void SetupSummon(string id, LiveOpsStatus status) { }

	private void SetupTrophyRoad(string id, LiveOpsStatus status) { }

	private void SetupTrophyRoadGraphic(IConfigTrophyRoad config) { }

	private void Update() { }

	public virtual void UpdateEvent(string id) { }

}

