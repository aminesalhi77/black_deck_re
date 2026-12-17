namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelGuildBoss
{

	public IReadOnlyDictionary<GuildBossDifficulty, IDataModelGuildBossDifficulty> Difficulties
	{
		 get { } //Length: 0
	}

	public bool IsActive
	{
		 get { } //Length: 0
	}

	public GuildBossDifficulty OpenDifficulty
	{
		 get { } //Length: 0
	}

	public int Revision
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<GuildBossDifficulty, IDataModelGuildBossDifficulty> get_Difficulties() { }

	public bool get_IsActive() { }

	public GuildBossDifficulty get_OpenDifficulty() { }

	public int get_Revision() { }

}

