namespace BlackDeck;

[NullableContext(1)]
public interface IDataEventDeckCardsChanged : IDataEventBase, IEventBase
{

	public IReadOnlyList<IDataModelCard> Cards
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IReadOnlyList<IDataModelCard> get_Cards() { }

	public void set_Cards(IReadOnlyList<IDataModelCard> value) { }

}

