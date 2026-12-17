namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "DungeonsConfig", menuName = "ScriptableObject/Dungeons/DungeonsConfig", order = 40)]
[Nullable(0)]
[NullableContext(1)]
internal class DungeonsConfig : CampaignConfig, IConfigDungeons, IConfigCampaign
{
	[Header("Data")]
	[SerializeField]
	internal List<DungeonConfig> dungeonsData; //Field offset: 0x50
	[SerializeField]
	private bool isDungeonFactionsLocked; //Field offset: 0x58
	private readonly List<Dictionary`2<Int32, IConfigCampaignStage>> _stagesById; //Field offset: 0x60
	private Dictionary<String, IDungeonConfig> dungeonsDataCache; //Field offset: 0x68
	private readonly List<ICampaignStages> _dungeonStages; //Field offset: 0x70

	private override IReadOnlyList<IDungeonConfig> BlackDeck.IConfigDungeons.DungeonsData
	{
		private get { } //Length: 8
	}

	public override IReadOnlyList<IConfigDungeonChapter> GetChapters
	{
		 get { } //Length: 108
	}

	public override IReadOnlyList<IDungeonConfig> GetDungeonData
	{
		 get { } //Length: 8
	}

	public override bool IsDungeonFactionsLocked
	{
		 get { } //Length: 8
	}

	public DungeonsConfig() { }

	private override IReadOnlyList<IDungeonConfig> BlackDeck.IConfigDungeons.get_DungeonsData() { }

	public override IReadOnlyList<IConfigDungeonChapter> get_GetChapters() { }

	public override IReadOnlyList<IDungeonConfig> get_GetDungeonData() { }

	public override bool get_IsDungeonFactionsLocked() { }

	public override IConfigDungeonChapter GetChapter(int num) { }

	public override IDungeonConfig GetDungeonDataById(string id) { }

	public override IConfigCampaignStage GetStage(int episodeNum, int id) { }

	public override IConfigCampaignStage GetStageData(int id) { }

	public override IReadOnlyList<IConfigCampaignStage> GetStages() { }

	public virtual void Init() { }

}

