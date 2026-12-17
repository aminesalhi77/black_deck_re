namespace BlackDeck;

public interface ISparringPitLevel
{

	public int UpgradePrice
	{
		 get { } //Length: 0
	}

	public int get_UpgradePrice() { }

	public double GetRegenTime(int rank) { }

	public int GetSpeedByRank(int rank) { }

}

