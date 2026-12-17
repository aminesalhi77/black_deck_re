using System;
using System.Collections.Generic;
using BlackDeck.Network;

namespace BlackDeck;

[Serializable]
public class NetworkResultGuildSearch : NetworkBackendResult
{
	public List<NetworkGuildInfo> Guilds;

	public string Cursor;

	public bool ResetOpen;

	public bool ResetLangTag;
}
