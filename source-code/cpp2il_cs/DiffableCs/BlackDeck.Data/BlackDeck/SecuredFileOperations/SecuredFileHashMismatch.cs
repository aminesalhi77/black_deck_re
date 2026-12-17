namespace BlackDeck.SecuredFileOperations;

public class SecuredFileHashMismatch : Exception
{

	[NullableContext(1)]
	public SecuredFileHashMismatch(string oldDebugData, string newDebugData) { }

}

