using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface ISeasonConfigProvider
{
	IReadOnlyList<IConfigLiveOpsEvent> GetSeasonEventsConfigsByType(string seasonId, ConfigEnums.LiveOpsEventType eventType);

	IConfigLiveOpsEvent GetSeasonConfig(string seasonId);

	List<IConfigLiveOpsEvent> GetSeasonConfigs();

	UniTask<IConfigSeason> GetSeasonConfigAsync(string seasonId);

	IReadOnlyList<IConfigCard> GetNewCardsConfigs(string seasonId, int currentWeek);

	IReadOnlyList<IConfigCard> GetOldPromoCardsConfigs(string seasonId);

	IReadOnlyList<IConfigCard> GetHubPromoCardsConfigs(string seasonId, int currentWeek);
}
