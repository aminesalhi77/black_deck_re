namespace BlackDeck;

[NullableContext(1)]
public interface IListDeckCardWrapper
{

	public IReadOnlyList<IDataModelCard> Cards
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelCard> get_Cards() { }

}

