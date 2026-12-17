namespace BlackDeck;

[NullableContext(1)]
public interface IConfigCardMiniGame
{

	public string CardImage
	{
		 get { } //Length: 0
	}

	public int CardPower
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigLootMiniGame> Loots
	{
		 get { } //Length: 0
	}

	public string get_CardImage() { }

	public int get_CardPower() { }

	public IReadOnlyList<IConfigLootMiniGame> get_Loots() { }

}

