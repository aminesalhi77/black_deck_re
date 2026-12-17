namespace BlackDeck;

public interface IGemMineLevel
{

	public int ResourceCap
	{
		 get { } //Length: 0
	}

	public int UpgradePrice
	{
		 get { } //Length: 0
	}

	public int get_ResourceCap() { }

	public int get_UpgradePrice() { }

	public double GetRegenTime() { }

}

