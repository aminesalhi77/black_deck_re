namespace BlackDeck.UI;

public class SeasonNewWeekWindowData : WindowData
{
	public IFeatureSeason FeatureSeason;

	public ILocalization Localization;

	public IConfigSeason SeasonConfig;

	public ISeasonCardSchedule SeasonCardSchedule;

	public string EventId;

	public string SummonType;

	public int CurrentWeek;

	public SeasonNewWeekWindowData(IFeatureSeason featureSeason, ILocalization localization, string eventId, string summonType, IConfigSeason seasonConfig, int currentWeek, ISeasonCardSchedule seasonCardSchedule)
	{
	}
}
