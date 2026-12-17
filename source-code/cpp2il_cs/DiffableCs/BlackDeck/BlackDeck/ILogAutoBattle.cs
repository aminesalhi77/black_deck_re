namespace BlackDeck;

[NullableContext(1)]
public interface ILogAutoBattle
{

	public int AllTurnNumber
	{
		 get { } //Length: 0
	}

	public int BattleResult
	{
		 get { } //Length: 0
	}

	public int EndEnemyDecPower
	{
		 get { } //Length: 0
	}

	public int EndPlayerDecPower
	{
		 get { } //Length: 0
	}

	public GameMode GameMode
	{
		 get { } //Length: 0
	}

	public long GuildBossDamage
	{
		 get { } //Length: 0
	}

	public GuildBossDifficulty GuildBossDifficulty
	{
		 get { } //Length: 0
	}

	public Dictionary<String, Object> Log
	{
		 get { } //Length: 0
	}

	public int StartEnemyDecPower
	{
		 get { } //Length: 0
	}

	public int StartPlayerDecPower
	{
		 get { } //Length: 0
	}

	public int get_AllTurnNumber() { }

	public int get_BattleResult() { }

	public int get_EndEnemyDecPower() { }

	public int get_EndPlayerDecPower() { }

	public GameMode get_GameMode() { }

	public long get_GuildBossDamage() { }

	public GuildBossDifficulty get_GuildBossDifficulty() { }

	public Dictionary<String, Object> get_Log() { }

	public int get_StartEnemyDecPower() { }

	public int get_StartPlayerDecPower() { }

	public string GetAnalyticsLog() { }

}

