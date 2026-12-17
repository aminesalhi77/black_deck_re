namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SeasonNewWeekWindowData : WindowData
{
	public IFeatureSeason FeatureSeason; //Field offset: 0x10
	public ILocalization Localization; //Field offset: 0x18
	public IConfigSeason SeasonConfig; //Field offset: 0x20
	public ISeasonCardSchedule SeasonCardSchedule; //Field offset: 0x28
	public string EventId; //Field offset: 0x30
	public string SummonType; //Field offset: 0x38
	public int CurrentWeek; //Field offset: 0x40

	public SeasonNewWeekWindowData(IFeatureSeason featureSeason, ILocalization localization, string eventId, string summonType, IConfigSeason seasonConfig, int currentWeek, ISeasonCardSchedule seasonCardSchedule) { }

}

