using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelCampaign
{
	IReadOnlyList<IDataModelProgressCampaign> Progress { get; }

	int LastCampaignEpisodeEntered { get; }

	int LastCampaignLevelEntered { get; }
}
