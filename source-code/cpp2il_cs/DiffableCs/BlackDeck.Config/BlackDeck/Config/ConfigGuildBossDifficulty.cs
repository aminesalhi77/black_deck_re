namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigGuildBossDifficulty", menuName = "ScriptableObject/Guilds/GuildBoss/ConfigGuildBossDifficulty", order = 104)]
[Nullable(0)]
[NullableContext(1)]
public class ConfigGuildBossDifficulty : BaseConfig, IConfigGuildBossDifficulty
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		[Nullable(0)]
		public ConfigGuildBossCard guildBossCard; //Field offset: 0x10

		public <>c__DisplayClass22_0() { }

		[NullableContext(0)]
		internal bool <GetRandomCard>b__0(string c) { }

	}

	[SerializeField]
	internal GuildBossDifficulty difficulty; //Field offset: 0x18
	[SerializeField]
	internal StageCardsConfig bossCard; //Field offset: 0x20
	[SerializeField]
	internal int bossHp; //Field offset: 0x28
	[SerializeField]
	internal string cardPoolTag; //Field offset: 0x30
	[SerializeField]
	internal List<ConfigGuildBossCard> cards; //Field offset: 0x38
	[SerializeField]
	internal ConfigGuildBossReward reward; //Field offset: 0x40
	[SerializeField]
	internal Color color; //Field offset: 0x48
	internal List<IConfigGuildBossCard> _randomCards; //Field offset: 0x58

	public override IStageCardsConfig BossCard
	{
		 get { } //Length: 8
	}

	public override int BossHp
	{
		 get { } //Length: 8
	}

	public override string CardPoolTag
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IConfigGuildBossCard> Cards
	{
		 get { } //Length: 8
	}

	public override Color Color
	{
		 get { } //Length: 12
	}

	public override GuildBossDifficulty Difficulty
	{
		 get { } //Length: 8
	}

	public override IConfigGuildBossReward Reward
	{
		 get { } //Length: 8
	}

	public ConfigGuildBossDifficulty() { }

	public override IStageCardsConfig get_BossCard() { }

	public override int get_BossHp() { }

	public override string get_CardPoolTag() { }

	public override IReadOnlyList<IConfigGuildBossCard> get_Cards() { }

	public override Color get_Color() { }

	public override GuildBossDifficulty get_Difficulty() { }

	public override IConfigGuildBossReward get_Reward() { }

	public override IConfigGuildBossCard GetRandomCard(IReadOnlyList<String> cardNames) { }

}

