namespace BlackDeck.Features;

public class VersionException : Exception
{

	[NullableContext(1)]
	public VersionException(string message) { }

}

