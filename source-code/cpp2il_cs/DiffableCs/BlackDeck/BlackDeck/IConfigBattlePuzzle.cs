namespace BlackDeck;

[NullableContext(1)]
public interface IConfigBattlePuzzle
{

	public IConfigMiniGame ConfigMiniGame
	{
		 get { } //Length: 0
	}

	public int StarAmount
	{
		 get { } //Length: 0
	}

	public IConfigMiniGame get_ConfigMiniGame() { }

	public int get_StarAmount() { }

}

