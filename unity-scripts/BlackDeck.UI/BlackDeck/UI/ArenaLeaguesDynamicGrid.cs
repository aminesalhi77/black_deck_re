namespace BlackDeck.UI;

public sealed class ArenaLeaguesDynamicGrid : DynamicGrid<ArenaLeagueElement, ArenaLeagueController>
{
	protected override string ElementPoolTag => null;

	protected override DynamicElement<ArenaLeagueElement, ArenaLeagueController> CreateDynamicElement()
	{
		return null;
	}
}
