namespace BlackDeck;

public interface IDataEventCardSkinAdded : IDataEventBase, IEventBase
{

	[Nullable(1)]
	public string SkinId
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	public SourceData Source
	{
		 get { } //Length: 0
	}

	[NullableContext(1)]
	public string get_SkinId() { }

	public SourceData get_Source() { }

}

