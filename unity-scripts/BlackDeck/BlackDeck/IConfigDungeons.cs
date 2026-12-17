using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigDungeons : IConfigCampaign
{
	bool IsDungeonFactionsLocked { get; }

	IReadOnlyList<IDungeonConfig> DungeonsData { get; }

	IReadOnlyList<IDungeonConfig> GetDungeonData { get; }

	new IReadOnlyList<IConfigDungeonChapter> GetChapters { get; }

	new void Init();

	IConfigCampaignStage GetStageData(int id);

	IDungeonConfig GetDungeonDataById(string id);

	IConfigCampaignStage GetStage(int episodeNum, int id);

	IReadOnlyList<IConfigCampaignStage> GetStages();

	new IConfigDungeonChapter GetChapter(int num);
}
