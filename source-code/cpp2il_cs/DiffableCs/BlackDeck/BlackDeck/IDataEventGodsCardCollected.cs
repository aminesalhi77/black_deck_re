namespace BlackDeck;

public interface IDataEventGodsCardCollected : IDataEventBase, IEventBase
{

	[Nullable(1)]
	public string CardName
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	public SourceData Source
	{
		 get { } //Length: 0
	}

	[NullableContext(1)]
	public string get_CardName() { }

	public SourceData get_Source() { }

}

