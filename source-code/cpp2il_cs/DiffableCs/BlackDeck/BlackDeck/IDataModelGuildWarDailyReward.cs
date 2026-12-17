namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelGuildWarDailyReward
{

	public string GuildId
	{
		 get { } //Length: 0
	}

	public bool IsClaimed
	{
		 get { } //Length: 0
	}

	public long StartTimeTicks
	{
		 get { } //Length: 0
	}

	public string WarId
	{
		 get { } //Length: 0
	}

	public string get_GuildId() { }

	public bool get_IsClaimed() { }

	public long get_StartTimeTicks() { }

	public string get_WarId() { }

}

