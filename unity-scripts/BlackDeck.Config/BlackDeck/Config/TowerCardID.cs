namespace BlackDeck.Config;

public class TowerCardID : ITowerCardID
{
	public string CardID { get; }

	public int Level { get; private set; }

	public int CagedLevel { get; private set; }

	public void SetLevel(int level)
	{
	}

	public void SetCagedLevel(int cagedLevel)
	{
	}

	public TowerCardID(string cardID, int level, int cagedLevel)
	{
	}
}
