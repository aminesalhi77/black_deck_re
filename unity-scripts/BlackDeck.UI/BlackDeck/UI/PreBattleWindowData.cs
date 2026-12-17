namespace BlackDeck.UI;

public class PreBattleWindowData : WindowData
{
	public bool IsShowTower;

	public ConfigEnums.GameMode GameModeType { get; }

	public PreBattleWindowData(ConfigEnums.GameMode gameModeType)
	{
	}
}
