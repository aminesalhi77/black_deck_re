using System;

namespace BlackDeck.SecuredFileOperations;

public class SecuredFileHashMismatch : Exception
{
	public SecuredFileHashMismatch(string oldDebugData, string newDebugData)
	{
	}
}
