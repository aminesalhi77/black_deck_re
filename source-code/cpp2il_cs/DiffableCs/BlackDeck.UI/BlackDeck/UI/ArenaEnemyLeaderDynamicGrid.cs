namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class ArenaEnemyLeaderDynamicGrid : DynamicGrid<ArenaEnemyLeaderElement, ArenaEnemyLeaderController>
{

	protected virtual string ElementPoolTag
	{
		 get { } //Length: 64
	}

	public ArenaEnemyLeaderDynamicGrid() { }

	protected virtual DynamicElement<ArenaEnemyLeaderElement, ArenaEnemyLeaderController> CreateDynamicElement() { }

	protected virtual string get_ElementPoolTag() { }

}

