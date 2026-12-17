namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class ArenaLeaguesDynamicGrid : DynamicGrid<ArenaLeagueElement, ArenaLeagueController>
{

	protected virtual string ElementPoolTag
	{
		 get { } //Length: 64
	}

	public ArenaLeaguesDynamicGrid() { }

	protected virtual DynamicElement<ArenaLeagueElement, ArenaLeagueController> CreateDynamicElement() { }

	protected virtual string get_ElementPoolTag() { }

}

