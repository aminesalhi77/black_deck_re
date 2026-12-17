using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigCampaignStage
{
	int StageID { get; }

	bool RandomPosition { get; }

	IReadOnlyList<IStageCardsConfig> StageCards { get; }

	float PowerDifferenceExponent { get; }

	int CardsForStars2 { get; }

	int CardsForStars3 { get; }
}
