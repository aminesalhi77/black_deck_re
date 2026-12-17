using System;
using System.Collections.Generic;

namespace BlackDeck;

public interface IFeatureSeason : IFeature
{
	event Action? OnTimerUpdated;

	void OpenCardInfo(IConfigCard cardConfig);

	void OpenSeasonTrophyRoadWindow(string seasonId);

	bool OpenSeasonTrophyRoadInfo(string seasonId, string trophyRoadId);

	void OpenSeasonBattlePassWindow(string seasonId);

	void OpenSeasonSummonWindow(string seasonId);

	void OpenSeasonPromoWindow(string seasonId);

	void OpenSeasonPromoWindow(string seasonId, int order, ConfigEnums.WindowOpenWhen condition);

	string GetTimerText(string seasonId);

	IConfigSeason GetSeasonConfig(string seasonId);

	IReadOnlyList<IConfigCard> GetNewCardsConfigs(string seasonId, int currentWeek = -1);

	IReadOnlyList<IConfigCard> GetOldPromoCardsConfigs(string seasonId);

	IReadOnlyList<IConfigCard> GetHubPromoCardsConfigs(string seasonId, int currentWeek = -1);

	bool IsSeasonActiveAndUnlocked(string? eventId);

	int? GetCurrentWeek(string seasonId);

	void OpenSeasonNewWeekPopUp(string seasonId);
}
