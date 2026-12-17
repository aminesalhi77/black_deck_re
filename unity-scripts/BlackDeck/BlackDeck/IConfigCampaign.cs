using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck;

public interface IConfigCampaign
{
	bool OnlyNextVictoryBtn { get; }

	IReadOnlyList<IDataLootStages> Items { get; }

	IReadOnlyList<IConfigCampaignChapter> GetChapters { get; }

	IReadOnlyList<Vector2> GetChaptersPositions { get; }

	IReadOnlyList<ListVector2> GetDotsPositions { get; }

	int Difficulty { get; }

	IConfigCampaignChapter GetChapter(int num);

	IConfigCampaignStage GetStageData(int id, int difficult = -1);

	IConfigCampaignStage GetStage(int episodeNum, int id, int difficult = -1);

	IReadOnlyList<IConfigCampaignStage> GetStages(int difficult = -1);

	int DifficultyByStage(IConfigCampaignStage stage);

	void Init();
}
