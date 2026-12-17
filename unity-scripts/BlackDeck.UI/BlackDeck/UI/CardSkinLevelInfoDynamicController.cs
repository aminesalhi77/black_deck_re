namespace BlackDeck.UI;

public sealed class CardSkinLevelInfoDynamicController
{
	public bool IsOpen { get; }

	public bool IsCurrentLevel { get; }

	public IConfigCardSkinStatLevel StatLevelConfig { get; }

	public CardSkinLevelInfoDynamicController(bool isOpen, bool isCurrentLevel, IConfigCardSkinStatLevel statLevelConfig)
	{
	}
}
