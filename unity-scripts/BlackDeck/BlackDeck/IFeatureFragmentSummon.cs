using System;
using System.Collections.Generic;

namespace BlackDeck;

public interface IFeatureFragmentSummon : IFeature
{
	event Action<IConfigCard> OnFragmentSummon;

	IReadOnlyList<IFragmentSummonCardConfig> GetAvailableIdsCardConfigs();

	string GetCardId(string gameItemId);

	IConfigCard GetCardConfig(string gameItemId);

	string GetShardId(string cardId);

	int GetShardCount(string cardId);

	int GetShardPrice(string cardId);

	void Summon(string cardId);

	void Transition(string cardId);

	int GetAlerts();

	bool IsCardLimit(string cardId);

	string GetPriceString(IConfigCard configCard, string format, bool highlightDeficit);
}
