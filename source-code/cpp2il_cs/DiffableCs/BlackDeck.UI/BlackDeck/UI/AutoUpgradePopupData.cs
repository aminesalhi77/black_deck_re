namespace BlackDeck.UI;

public class AutoUpgradePopupData : WindowData
{
	public int CurrentLevel; //Field offset: 0x10
	[Nullable(1)]
	public AutoUpgradePopupDataResult Result; //Field offset: 0x18

	public AutoUpgradePopupData() { }

}

