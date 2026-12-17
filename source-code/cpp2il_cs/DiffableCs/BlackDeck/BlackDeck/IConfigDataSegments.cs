namespace BlackDeck;

[NullableContext(1)]
public interface IConfigDataSegments
{

	public IReadOnlyList<IDataSegment> Segments
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataSegment> get_Segments() { }

}

