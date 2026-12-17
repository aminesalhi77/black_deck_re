namespace BlackDeck;

[NullableContext(1)]
public interface IConfigCampaign
{

	public int Difficulty
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigCampaignChapter> GetChapters
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<Vector2> GetChaptersPositions
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<ListVector2> GetDotsPositions
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataLootStages> Items
	{
		 get { } //Length: 0
	}

	public bool OnlyNextVictoryBtn
	{
		 get { } //Length: 0
	}

	public int DifficultyByStage(IConfigCampaignStage stage) { }

	public int get_Difficulty() { }

	public IReadOnlyList<IConfigCampaignChapter> get_GetChapters() { }

	public IReadOnlyList<Vector2> get_GetChaptersPositions() { }

	public IReadOnlyList<ListVector2> get_GetDotsPositions() { }

	public IReadOnlyList<IDataLootStages> get_Items() { }

	public bool get_OnlyNextVictoryBtn() { }

	public IConfigCampaignChapter GetChapter(int num) { }

	public IConfigCampaignStage GetStage(int episodeNum, int id, int difficult = -1) { }

	public IConfigCampaignStage GetStageData(int id, int difficult = -1) { }

	public IReadOnlyList<IConfigCampaignStage> GetStages(int difficult = -1) { }

	public void Init() { }

}

