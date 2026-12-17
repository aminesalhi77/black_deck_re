namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "AIConfig", menuName = "ScriptableObject/Configs/AIConfig", order = 0)]
[Nullable(0)]
[NullableContext(1)]
internal class AIConfig : BaseConfig, IConfigAI
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		[Nullable(0)]
		public string dungeonId; //Field offset: 0x10

		public <>c__DisplayClass11_0() { }

		[NullableContext(0)]
		internal bool <GetDataAI>b__0(AIDungeonConfig config) { }

	}

	[Header("Campaign")]
	[SerializeField]
	private DataAI botCampaign; //Field offset: 0x18
	[SerializeField]
	private DataAI playerCampaign; //Field offset: 0x20
	[Header("Dungeon")]
	[SerializeField]
	private List<AIDungeonConfig> dungeons; //Field offset: 0x28
	[Header("Tower")]
	[SerializeField]
	private DataAI botTower; //Field offset: 0x30
	[SerializeField]
	private DataAI playerTower; //Field offset: 0x38
	[Header("PVP")]
	[SerializeField]
	private DataAI botPVP; //Field offset: 0x40
	[SerializeField]
	private DataAI playerPVP; //Field offset: 0x48
	[Header("GuildBoss")]
	[SerializeField]
	private DataAI botGuildBoss; //Field offset: 0x50
	[SerializeField]
	private DataAI playerGuildBoss; //Field offset: 0x58
	[Header("GuildWar")]
	[SerializeField]
	private DataAI botGuildWar; //Field offset: 0x60
	[SerializeField]
	private DataAI playerGuildWar; //Field offset: 0x68

	public AIConfig() { }

	public override IDataAI CreateDataAI(AIMode mode, float difficulty, float perfectChance, float errorChance) { }

	public override IDataAI GetDataAI(GameMode mode, bool isBot, string dungeonId = "") { }

}

