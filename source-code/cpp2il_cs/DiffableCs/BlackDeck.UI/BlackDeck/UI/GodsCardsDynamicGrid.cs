namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GodsCardsDynamicGrid : CardsDynamicGrid
{

	protected virtual string ElementPoolTag
	{
		 get { } //Length: 64
	}

	public GodsCardsDynamicGrid() { }

	protected virtual string get_ElementPoolTag() { }

}

