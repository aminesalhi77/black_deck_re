namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigGuildBosses", menuName = "ScriptableObject/Guilds/GuildBoss/ConfigGuildBosses", order = 104)]
[Nullable(0)]
[NullableContext(1)]
public class ConfigGuildBosses : BaseConfig, IConfigGuildBosses, IAutoConfigurable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<ConfigGuildBoss, GuildBossType> <>9__17_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<ConfigGuildBoss, ConfigGuildBoss> <>9__17_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<ConfigGuildBossUpgradeAfterBattle, GuildBossDifficulty> <>9__18_0; //Field offset: 0x18
		[Nullable(0)]
		public static Func<ConfigGuildBossUpgradeAfterBattle, DataCardUpgradeAfterBattleConfig> <>9__18_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal GuildBossType <GetGuildBoss>b__17_0(ConfigGuildBoss b) { }

		[NullableContext(0)]
		internal ConfigGuildBoss <GetGuildBoss>b__17_1(ConfigGuildBoss b) { }

		[NullableContext(0)]
		internal GuildBossDifficulty <GetUpgradeAfterBattle>b__18_0(ConfigGuildBossUpgradeAfterBattle u) { }

		[NullableContext(0)]
		internal DataCardUpgradeAfterBattleConfig <GetUpgradeAfterBattle>b__18_1(ConfigGuildBossUpgradeAfterBattle u) { }

	}

	[SerializeField]
	private List<ConfigGuildBoss> bosses; //Field offset: 0x18
	[SerializeField]
	private List<ConfigGuildBossUpgradeAfterBattle> upgradeAfterBattle; //Field offset: 0x20
	[SerializeField]
	private int energyCost; //Field offset: 0x28
	[SerializeField]
	private int energyCup; //Field offset: 0x2C
	[SerializeField]
	private int energyRegenBaseValue; //Field offset: 0x30
	private Dictionary<GuildBossType, ConfigGuildBoss> _bossesCache; //Field offset: 0x38
	private Dictionary<GuildBossDifficulty, DataCardUpgradeAfterBattleConfig> _upgradeAfterBattleCache; //Field offset: 0x40

	public IReadOnlyList<ConfigGuildBoss> Bosses
	{
		 get { } //Length: 8
	}

	public override int EnergyCost
	{
		 get { } //Length: 8
	}

	public override int EnergyCup
	{
		 get { } //Length: 8
	}

	public override int EnergyRegenBaseValue
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IConfigGuildBoss> GuildBosses
	{
		 get { } //Length: 8
	}

	public ConfigGuildBosses() { }

	public IReadOnlyList<ConfigGuildBoss> get_Bosses() { }

	public override int get_EnergyCost() { }

	public override int get_EnergyCup() { }

	public override int get_EnergyRegenBaseValue() { }

	public override IReadOnlyList<IConfigGuildBoss> get_GuildBosses() { }

	[NullableContext(2)]
	public override IConfigGuildBoss GetGuildBoss(GuildBossType guildBossType) { }

	public override IDataCardUpgradeAfterBattleConfig GetUpgradeAfterBattle(GuildBossDifficulty difficulty) { }

	public override void UpdateConfig(bool strict) { }

}

