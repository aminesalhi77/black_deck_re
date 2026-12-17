namespace BlackDeck.UI;

public class FoilCardInfoPopUpDynamicController
{
	public IConfigFoilLevel ConfigFoilLevel { get; }

	public bool IsOpen { get; }

	public bool IsCurrentLevel { get; }

	public FoilCardInfoPopUpDynamicController(IConfigFoilLevel configFoilLevel, bool isOpen, bool isCurrentLevel)
	{
	}
}
