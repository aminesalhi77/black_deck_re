namespace BlackDeck;

public interface IEvolveClassPointsBonus
{

	public RarityType RarityType
	{
		 get { } //Length: 0
	}

	public RarityType get_RarityType() { }

	public int GetBonus(int rank) { }

}

