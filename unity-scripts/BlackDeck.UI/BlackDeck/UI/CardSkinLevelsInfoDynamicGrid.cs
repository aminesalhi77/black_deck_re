namespace BlackDeck.UI;

public sealed class CardSkinLevelsInfoDynamicGrid : DynamicGrid<CardSkinLevelInfoItem, CardSkinLevelInfoDynamicController>
{
	protected override string ElementPoolTag => null;

	protected override DynamicElement<CardSkinLevelInfoItem, CardSkinLevelInfoDynamicController> CreateDynamicElement()
	{
		return null;
	}
}
