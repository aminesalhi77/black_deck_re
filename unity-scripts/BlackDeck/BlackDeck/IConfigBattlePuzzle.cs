namespace BlackDeck;

public interface IConfigBattlePuzzle
{
	int StarAmount { get; }

	IConfigMiniGame ConfigMiniGame { get; }
}
