using System.Collections.Generic;

namespace BlackDeck;

public interface ICampaignStages
{
	IReadOnlyList<IConfigCampaignStage> GetStages { get; }
}
