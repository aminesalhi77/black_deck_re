namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigGuildBoss", menuName = "ScriptableObject/Guilds/GuildBoss/ConfigGuildBoss", order = 104)]
[Nullable(0)]
[NullableContext(1)]
public class ConfigGuildBoss : BaseConfig, IConfigGuildBoss
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<ConfigGuildBossDifficulty, GuildBossDifficulty> <>9__31_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<ConfigGuildBossDifficulty, ConfigGuildBossDifficulty> <>9__31_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal GuildBossDifficulty <GetGuildBossDifficulty>b__31_0(ConfigGuildBossDifficulty d) { }

		[NullableContext(0)]
		internal ConfigGuildBossDifficulty <GetGuildBossDifficulty>b__31_1(ConfigGuildBossDifficulty d) { }

	}

	[SerializeField]
	internal GuildBossType bossType; //Field offset: 0x18
	[SerializeField]
	internal string bigIcon; //Field offset: 0x20
	[SerializeField]
	internal string banner; //Field offset: 0x28
	[SerializeField]
	internal string back; //Field offset: 0x30
	[SerializeField]
	internal List<ConfigGuildBossDifficulty> difficulties; //Field offset: 0x38
	[SerializeField]
	internal SerializableDateTimeUtc startTime; //Field offset: 0x40
	[SerializeField]
	internal int activeMinutes; //Field offset: 0x48
	[SerializeField]
	internal int disableMinutes; //Field offset: 0x4C
	private Dictionary<GuildBossDifficulty, ConfigGuildBossDifficulty> _difficultiesCache; //Field offset: 0x50

	public override int ActiveMinutes
	{
		 get { } //Length: 8
	}

	public override string Back
	{
		 get { } //Length: 8
	}

	public override string Banner
	{
		 get { } //Length: 8
	}

	public override string BigIcon
	{
		 get { } //Length: 8
	}

	public override GuildBossType BossType
	{
		 get { } //Length: 8
	}

	public override string DescriptionLocKey
	{
		 get { } //Length: 132
	}

	public override IReadOnlyList<IConfigGuildBossDifficulty> Difficulties
	{
		 get { } //Length: 8
	}

	public override int DisableMinutes
	{
		 get { } //Length: 8
	}

	public ConfigGuildBossDifficulty GuildBoss
	{
		 get { } //Length: 72
	}

	public override string NameLocKey
	{
		 get { } //Length: 132
	}

	public override DateTime StartTime
	{
		 get { } //Length: 28
	}

	public ConfigGuildBoss() { }

	public override int get_ActiveMinutes() { }

	public override string get_Back() { }

	public override string get_Banner() { }

	public override string get_BigIcon() { }

	public override GuildBossType get_BossType() { }

	public override string get_DescriptionLocKey() { }

	public override IReadOnlyList<IConfigGuildBossDifficulty> get_Difficulties() { }

	public override int get_DisableMinutes() { }

	public ConfigGuildBossDifficulty get_GuildBoss() { }

	public override string get_NameLocKey() { }

	public override DateTime get_StartTime() { }

	[NullableContext(2)]
	public override IConfigGuildBossDifficulty GetGuildBossDifficulty(GuildBossDifficulty guildBossDifficulty) { }

}

