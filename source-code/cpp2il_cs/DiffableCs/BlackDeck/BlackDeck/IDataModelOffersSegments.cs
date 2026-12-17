namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelOffersSegments
{

	public IReadOnlyCollection<String> Segments
	{
		 get { } //Length: 0
	}

	public IReadOnlyCollection<String> get_Segments() { }

}

