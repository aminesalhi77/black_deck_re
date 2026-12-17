namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureSeason : IFeature
{

	[Nullable(2)]
	public event Action OnTimerUpdated
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 add { } //Length: 0
		[CompilerGenerated]
		[NullableContext(2)]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	[NullableContext(2)]
	public void add_OnTimerUpdated(Action value) { }

	public Nullable<Int32> GetCurrentWeek(string seasonId) { }

	public IReadOnlyList<IConfigCard> GetHubPromoCardsConfigs(string seasonId, int currentWeek = -1) { }

	public IReadOnlyList<IConfigCard> GetNewCardsConfigs(string seasonId, int currentWeek = -1) { }

	public IReadOnlyList<IConfigCard> GetOldPromoCardsConfigs(string seasonId) { }

	public IConfigSeason GetSeasonConfig(string seasonId) { }

	public string GetTimerText(string seasonId) { }

	[NullableContext(2)]
	public bool IsSeasonActiveAndUnlocked(string eventId) { }

	public void OpenCardInfo(IConfigCard cardConfig) { }

	public void OpenSeasonBattlePassWindow(string seasonId) { }

	public void OpenSeasonNewWeekPopUp(string seasonId) { }

	public void OpenSeasonPromoWindow(string seasonId) { }

	public void OpenSeasonPromoWindow(string seasonId, int order, WindowOpenWhen condition) { }

	public void OpenSeasonSummonWindow(string seasonId) { }

	public bool OpenSeasonTrophyRoadInfo(string seasonId, string trophyRoadId) { }

	public void OpenSeasonTrophyRoadWindow(string seasonId) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void remove_OnTimerUpdated(Action value) { }

}

