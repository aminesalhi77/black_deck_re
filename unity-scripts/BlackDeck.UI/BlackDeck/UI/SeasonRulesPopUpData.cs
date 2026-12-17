namespace BlackDeck.UI;

public class SeasonRulesPopUpData : WindowData
{
	public string SeasonId { get; private set; }

	public IConfigSeason SeasonConfig { get; private set; }

	public IConfigTrophyRoad TrophyRoadConfig { get; private set; }

	public IConfigLiveOpsSummon SummonConfig { get; private set; }

	public SeasonRulesPopUpData(string seasonId, IConfigSeason seasonConfig, IConfigTrophyRoad trophyRoadConfig, IConfigLiveOpsSummon summonConfig)
	{
	}
}
