namespace BlackDeck;

[NullableContext(1)]
public interface IConfigGuildBoss
{

	public int ActiveMinutes
	{
		 get { } //Length: 0
	}

	public string Back
	{
		 get { } //Length: 0
	}

	public string Banner
	{
		 get { } //Length: 0
	}

	public string BigIcon
	{
		 get { } //Length: 0
	}

	public GuildBossType BossType
	{
		 get { } //Length: 0
	}

	public string DescriptionLocKey
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigGuildBossDifficulty> Difficulties
	{
		 get { } //Length: 0
	}

	public int DisableMinutes
	{
		 get { } //Length: 0
	}

	public string NameLocKey
	{
		 get { } //Length: 0
	}

	public DateTime StartTime
	{
		 get { } //Length: 0
	}

	public int get_ActiveMinutes() { }

	public string get_Back() { }

	public string get_Banner() { }

	public string get_BigIcon() { }

	public GuildBossType get_BossType() { }

	public string get_DescriptionLocKey() { }

	public IReadOnlyList<IConfigGuildBossDifficulty> get_Difficulties() { }

	public int get_DisableMinutes() { }

	public string get_NameLocKey() { }

	public DateTime get_StartTime() { }

	[NullableContext(2)]
	public IConfigGuildBossDifficulty GetGuildBossDifficulty(GuildBossDifficulty guildBossDifficulty) { }

}

