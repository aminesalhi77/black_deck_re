using System.Collections.Generic;

namespace BlackDeck;

public interface IFeatureCampaignChapter
{
	IReadOnlyList<IDataModelProgressCampaign> LevelProgress { get; }

	bool IsComplete(ConfigEnums.Difficult difficult);

	bool IsReached(ConfigEnums.Difficult difficult);

	bool IsLast();

	void UpdateLevels(IReadOnlyList<IDataModelProgressCampaign> levelProgresses);

	void CalculateIsReached(int i);
}
