namespace BlackDeck;

public interface IDataEventSummon : IDataEventBase, IEventBase
{

	[Nullable(1)]
	public IReadOnlyList<ISummonItem> SummonedItems
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	[NullableContext(1)]
	public IReadOnlyList<ISummonItem> get_SummonedItems() { }

}

