using System;

namespace BlackDeck.Network;

public class ClientExceptionInNetworkRequest : NetworkError
{
	public Exception Exception { get; private set; }

	public ClientExceptionInNetworkRequest(Exception ex, string addDescription)
		: base(null, null)
	{
	}
}
