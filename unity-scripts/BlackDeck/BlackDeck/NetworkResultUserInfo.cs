using System;
using BlackDeck.Network;

namespace BlackDeck;

[Serializable]
public class NetworkResultUserInfo : NetworkBackendResult
{
	public NetworkUserInfo UserInfo;
}
