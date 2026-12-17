using System;
using BlackDeck.Network;

namespace BlackDeck;

[Serializable]
public class NetworkResultFragmentsSendHelp : NetworkBackendResult
{
	public bool NotSuccessHelp;
}
