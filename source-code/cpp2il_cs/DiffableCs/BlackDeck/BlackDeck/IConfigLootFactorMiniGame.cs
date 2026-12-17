namespace BlackDeck;

public interface IConfigLootFactorMiniGame
{

	public LootFactorType FactorType
	{
		 get { } //Length: 0
	}

	public int FactorValue
	{
		 get { } //Length: 0
	}

	public LootFactorType get_FactorType() { }

	public int get_FactorValue() { }

}

