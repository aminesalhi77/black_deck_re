namespace BlackDeck;

public class VersionDataException : Exception
{

	[NullableContext(1)]
	public VersionDataException(string collectionId, string dataVersion) { }

}

