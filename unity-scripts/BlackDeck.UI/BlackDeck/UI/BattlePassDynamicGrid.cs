namespace BlackDeck.UI;

public class BattlePassDynamicGrid : DynamicGrid<BattlePassLevelElement, BattlePassDynamicGridController>
{
	protected override string ElementPoolTag => null;

	protected override DynamicElement<BattlePassLevelElement, BattlePassDynamicGridController> CreateDynamicElement()
	{
		return null;
	}
}
