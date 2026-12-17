namespace BlackDeck;

[NullableContext(1)]
public interface IConfigArenaLeagueDp
{

	public Int32[] Cups
	{
		 get { } //Length: 0
	}

	public int DailyLossesCount
	{
		 get { } //Length: 0
	}

	public Int32[] DeckPower
	{
		 get { } //Length: 0
	}

	public Leagues League
	{
		 get { } //Length: 0
	}

	public Int32[] get_Cups() { }

	public int get_DailyLossesCount() { }

	public Int32[] get_DeckPower() { }

	public Leagues get_League() { }

}

