namespace BlackDeck.UI;

public class WindowDataMiniGame : WindowData
{
	[Nullable(1)]
	public IConfigMiniGame GameConfig; //Field offset: 0x10
	public bool IsTutorial; //Field offset: 0x18

	public WindowDataMiniGame() { }

}

