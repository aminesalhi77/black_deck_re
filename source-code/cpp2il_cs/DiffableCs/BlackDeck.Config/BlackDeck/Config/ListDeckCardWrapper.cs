namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ListDeckCardWrapper : IListDeckCardWrapper
{
	[SerializeField]
	private List<IDataModelCard> _cards; //Field offset: 0x10

	public override IReadOnlyList<IDataModelCard> Cards
	{
		 get { } //Length: 124
	}

	public ListDeckCardWrapper() { }

	public override IReadOnlyList<IDataModelCard> get_Cards() { }

}

