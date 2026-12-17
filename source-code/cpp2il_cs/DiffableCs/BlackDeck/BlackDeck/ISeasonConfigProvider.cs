namespace BlackDeck;

[NullableContext(1)]
public interface ISeasonConfigProvider
{

	public IReadOnlyList<IConfigCard> GetHubPromoCardsConfigs(string seasonId, int currentWeek) { }

	public IReadOnlyList<IConfigCard> GetNewCardsConfigs(string seasonId, int currentWeek) { }

	public IReadOnlyList<IConfigCard> GetOldPromoCardsConfigs(string seasonId) { }

	public IConfigLiveOpsEvent GetSeasonConfig(string seasonId) { }

	public UniTask<IConfigSeason> GetSeasonConfigAsync(string seasonId) { }

	public List<IConfigLiveOpsEvent> GetSeasonConfigs() { }

	public IReadOnlyList<IConfigLiveOpsEvent> GetSeasonEventsConfigsByType(string seasonId, LiveOpsEventType eventType) { }

}

