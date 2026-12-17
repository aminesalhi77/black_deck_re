namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureSeason : FeatureBase, IFeatureSeason, IFeature
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		[Nullable(0)]
		public FeatureSeason <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public IConfigLiveOpsEvent seasonShopConfig; //Field offset: 0x18
		[Nullable(0)]
		public string seasonId; //Field offset: 0x20
		[Nullable(0)]
		public IConfigLiveOpsEvent seasonConfig; //Field offset: 0x28
		[Nullable(0)]
		public IConfigLiveOpsEvent seasonTrophyRoadConfig; //Field offset: 0x30
		[Nullable(0)]
		public IConfigLiveOpsEvent seasonSummonConfig; //Field offset: 0x38

		public <>c__DisplayClass20_0() { }

		internal void <OpenSeasonTrophyRoadWindow>b__0() { }

		internal void <OpenSeasonTrophyRoadWindow>g__OnInfoButtonClick|1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass40_0
	{
		[Nullable(0)]
		public FeatureSeason <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public string seasonId; //Field offset: 0x18

		public <>c__DisplayClass40_0() { }

		internal void <GetSeasonWindowData>b__0() { }

	}

	[CompilerGenerated]
	[Nullable(2)]
	private Action OnTimerUpdated; //Field offset: 0x10
	private IUI _ui; //Field offset: 0x18
	private IConfig _config; //Field offset: 0x20
	private IAssets _assets; //Field offset: 0x28
	private ILocalization _localization; //Field offset: 0x30
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0x38
	private IFeatureTrophyRoad _featureTrophyRoad; //Field offset: 0x40
	private IFeatureTimer _featureTimer; //Field offset: 0x48
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x50
	private IFeatureSummon _featureSummon; //Field offset: 0x58
	private SeasonPlayerDataModel _playerDataModel; //Field offset: 0x60
	private ISeasonConfigProvider _configProvider; //Field offset: 0x68
	private bool _isInitialized; //Field offset: 0x70
	private DataFeatureSeason _dataFeatureSeason; //Field offset: 0x78

	[Nullable(2)]
	public override event Action OnTimerUpdated
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 add { } //Length: 156
		[CompilerGenerated]
		[NullableContext(2)]
		 remove { } //Length: 156
	}

	private Dictionary<String, Int32> _shownNewWeekPopUps
	{
		private get { } //Length: 28
		private set { } //Length: 28
	}

	public FeatureSeason() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <GetActiveSeasonEventConfig>b__39_0(IConfigLiveOpsEvent config) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void add_OnTimerUpdated(Action value) { }

	private Dictionary<String, Int32> get__shownNewWeekPopUps() { }

	private IConfigLiveOpsEvent GetActiveSeasonEventConfig(string seasonId, LiveOpsEventType eventType) { }

	public override Nullable<Int32> GetCurrentWeek(string seasonId) { }

	public override IReadOnlyList<IConfigCard> GetHubPromoCardsConfigs(string seasonId, int currentWeek) { }

	public override IReadOnlyList<IConfigCard> GetNewCardsConfigs(string seasonId, int currentWeek) { }

	private Dictionary<String, Int32> GetNewWeekPopUpSavedData() { }

	public override IReadOnlyList<IConfigCard> GetOldPromoCardsConfigs(string seasonId) { }

	public override IConfigSeason GetSeasonConfig(string seasonId) { }

	private SeasonNewWeekWindowData GetSeasonNewWeekPopUpData(string seasonId) { }

	private SeasonWindowData GetSeasonWindowData(string seasonId) { }

	public override string GetTimerText(string seasonId) { }

	private bool IsNewWeekPopUpAvailable(string seasonId) { }

	[NullableContext(2)]
	public override bool IsSeasonActiveAndUnlocked(string eventId) { }

	public virtual void OnInitialized() { }

	public override void OpenCardInfo(IConfigCard cardConfig) { }

	public override void OpenSeasonBattlePassWindow(string seasonId) { }

	public void OpenSeasonEventHubWindow(string seasonId) { }

	public override void OpenSeasonNewWeekPopUp(string seasonId) { }

	public override void OpenSeasonPromoWindow(string seasonId, int order, WindowOpenWhen condition) { }

	public override void OpenSeasonPromoWindow(string seasonId) { }

	public override void OpenSeasonSummonWindow(string seasonId) { }

	public override bool OpenSeasonTrophyRoadInfo(string seasonId, string trophyRoadId) { }

	public override void OpenSeasonTrophyRoadWindow(string seasonId) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void remove_OnTimerUpdated(Action value) { }

	private void SaveNewWeekPopUpSavedData() { }

	private void set__shownNewWeekPopUps(Dictionary<String, Int32> value) { }

	private void UpdateTimer() { }

}

