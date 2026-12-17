namespace BlackDeck;

[NullableContext(1)]
public interface IConfigMiniGames
{

	public IReadOnlyList<IConfigBattlePuzzle> ConfigBattlePuzzles
	{
		 get { } //Length: 0
	}

	public IConfigMiniGame ConfigLoadingMiniGameClassic
	{
		 get { } //Length: 0
	}

	public IConfigMiniGame ConfigLoadingMiniGameMahjong
	{
		 get { } //Length: 0
	}

	public bool IsActive
	{
		 get { } //Length: 0
	}

	public int WithoutTutorialFingerPuzzleLevel
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigBattlePuzzle> get_ConfigBattlePuzzles() { }

	public IConfigMiniGame get_ConfigLoadingMiniGameClassic() { }

	public IConfigMiniGame get_ConfigLoadingMiniGameMahjong() { }

	public bool get_IsActive() { }

	public int get_WithoutTutorialFingerPuzzleLevel() { }

}

