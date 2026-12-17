namespace BlackDeck;

public interface IBattleStats
{

	public int Attacked
	{
		 get { } //Length: 0
	}

	public bool CardWasDead
	{
		 get { } //Length: 0
	}

	public int TurnEntered
	{
		 get { } //Length: 0
	}

	public int TurnWhenDied
	{
		 get { } //Length: 0
	}

	public int WasAttacked
	{
		 get { } //Length: 0
	}

	public int get_Attacked() { }

	public bool get_CardWasDead() { }

	public int get_TurnEntered() { }

	public int get_TurnWhenDied() { }

	public int get_WasAttacked() { }

}

