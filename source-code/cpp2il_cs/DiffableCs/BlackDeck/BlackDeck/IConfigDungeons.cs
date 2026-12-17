namespace BlackDeck;

[NullableContext(1)]
public interface IConfigDungeons : IConfigCampaign
{

	public IReadOnlyList<IDungeonConfig> DungeonsData
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigDungeonChapter> GetChapters
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDungeonConfig> GetDungeonData
	{
		 get { } //Length: 0
	}

	public bool IsDungeonFactionsLocked
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDungeonConfig> get_DungeonsData() { }

	public IReadOnlyList<IConfigDungeonChapter> get_GetChapters() { }

	public IReadOnlyList<IDungeonConfig> get_GetDungeonData() { }

	public bool get_IsDungeonFactionsLocked() { }

	public IConfigDungeonChapter GetChapter(int num) { }

	public IDungeonConfig GetDungeonDataById(string id) { }

	public IConfigCampaignStage GetStage(int episodeNum, int id) { }

	public IConfigCampaignStage GetStageData(int id) { }

	public IReadOnlyList<IConfigCampaignStage> GetStages() { }

	public void Init() { }

}

