namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "Campaign", menuName = "ScriptableObject/Campaign/CampaignConfig", order = 40)]
[Nullable(0)]
[NullableContext(1)]
internal class CampaignConfig : BaseConfig, IConfigCampaign, IAutoConfigurable
{
	[Header("Chapters")]
	[SerializeField]
	private bool onlyNextVictoryBtn; //Field offset: 0x18
	[SerializeField]
	private List<CampaignChapter> chapters; //Field offset: 0x20
	[HideInInspector]
	[SerializeField]
	private List<Vector2> chaptersPositions; //Field offset: 0x28
	[HideInInspector]
	[SerializeField]
	private List<ListVector2> dotsPositions; //Field offset: 0x30
	[Header("Loot")]
	[SerializeField]
	private List<DataLootStages> items; //Field offset: 0x38
	[Header("Stages")]
	[SerializeField]
	private List<CampaignStages> campaignStages; //Field offset: 0x40
	private readonly List<Dictionary`2<Int32, IConfigCampaignStage>> _stagesById; //Field offset: 0x48

	public override int Difficulty
	{
		 get { } //Length: 8
	}

	public IReadOnlyList<ICampaignStages> GetCampaignStages
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IConfigCampaignChapter> GetChapters
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<Vector2> GetChaptersPositions
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<ListVector2> GetDotsPositions
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IDataLootStages> Items
	{
		 get { } //Length: 8
	}

	public override bool OnlyNextVictoryBtn
	{
		 get { } //Length: 8
	}

	public CampaignConfig() { }

	private void DifficultClamp(ref int difficultClamp) { }

	public override int DifficultyByStage(IConfigCampaignStage stage) { }

	public override int get_Difficulty() { }

	public IReadOnlyList<ICampaignStages> get_GetCampaignStages() { }

	public override IReadOnlyList<IConfigCampaignChapter> get_GetChapters() { }

	public override IReadOnlyList<Vector2> get_GetChaptersPositions() { }

	public override IReadOnlyList<ListVector2> get_GetDotsPositions() { }

	public override IReadOnlyList<IDataLootStages> get_Items() { }

	public override bool get_OnlyNextVictoryBtn() { }

	public override IConfigCampaignChapter GetChapter(int num) { }

	public override IConfigCampaignStage GetStage(int episodeNum, int id, int difficult = -1) { }

	public override IConfigCampaignStage GetStageData(int id, int difficult = -1) { }

	public override IReadOnlyList<IConfigCampaignStage> GetStages(int difficult = -1) { }

	public override void Init() { }

	public override void UpdateConfig(bool strict) { }

}

