namespace BlackDeck.UI;

public class TraitifyInfoPopUpDynamicController
{
	public IConfigTraitLevel Config { get; }

	public string AbilitySpriteName { get; }

	public bool IsOpen { get; }

	public bool IsCurrentLevel { get; }

	public TraitifyInfoPopUpDynamicController(IConfigTraitLevel config, string abilitySpriteName, bool isOpen, bool isCurrentLevel)
	{
	}
}
