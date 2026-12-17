namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelGuilds
{

	public string GuildId
	{
		 get { } //Length: 0
	}

	public int GuildLevel
	{
		 get { } //Length: 0
	}

	public GuildRole GuildRole
	{
		 get { } //Length: 0
	}

	public bool IsLegendarySundayActive
	{
		 get { } //Length: 0
	}

	public bool IsQuestsNewAlert
	{
		 get { } //Length: 0
	}

	public bool IsShowJoinedPopUp
	{
		 get { } //Length: 0
	}

	public bool IsShowKickedPopUp
	{
		 get { } //Length: 0
	}

	public int JoinGuildLevel
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<Int32, Boolean> LevelRewards
	{
		 get { } //Length: 0
	}

	public string get_GuildId() { }

	public int get_GuildLevel() { }

	public GuildRole get_GuildRole() { }

	public bool get_IsLegendarySundayActive() { }

	public bool get_IsQuestsNewAlert() { }

	public bool get_IsShowJoinedPopUp() { }

	public bool get_IsShowKickedPopUp() { }

	public int get_JoinGuildLevel() { }

	public IReadOnlyDictionary<Int32, Boolean> get_LevelRewards() { }

}

