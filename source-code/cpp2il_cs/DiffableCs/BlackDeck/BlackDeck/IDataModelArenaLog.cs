namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelArenaLog
{

	public int CupsDelta
	{
		 get { } //Length: 0
	}

	public IDataModelArenaPlayer Enemy
	{
		 get { } //Length: 0
	}

	public NetworkGuildInfo GuildInfo
	{
		 get { } //Length: 0
	}

	public bool IsWin
	{
		 get { } //Length: 0
	}

	public DateTime Time
	{
		 get { } //Length: 0
	}

	public DataArenaLogType Type
	{
		 get { } //Length: 0
	}

	public int get_CupsDelta() { }

	public IDataModelArenaPlayer get_Enemy() { }

	public NetworkGuildInfo get_GuildInfo() { }

	public bool get_IsWin() { }

	public DateTime get_Time() { }

	public DataArenaLogType get_Type() { }

}

