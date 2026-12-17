namespace BlackDeck;

[NullableContext(1)]
public interface IConfigLootMiniGame
{

	public IConfigLootFactorMiniGame LootFactor
	{
		 get { } //Length: 0
	}

	public string LootImage
	{
		 get { } //Length: 0
	}

	public string TransformationImage
	{
		 get { } //Length: 0
	}

	public IConfigLootFactorMiniGame get_LootFactor() { }

	public string get_LootImage() { }

	public string get_TransformationImage() { }

}

