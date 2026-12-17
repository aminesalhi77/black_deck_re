namespace BlackDeck;

[NullableContext(1)]
public interface IConfigDailyRewards
{

	public int BlockDays
	{
		 get { } //Length: 0
	}

	public int LineDays
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataLoot> Rewards
	{
		 get { } //Length: 0
	}

	public int get_BlockDays() { }

	public int get_LineDays() { }

	public IReadOnlyList<IDataLoot> get_Rewards() { }

}

