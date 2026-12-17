using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkGuildBossRevision
{
	[JsonProperty("Type")]
	private int type;

	[JsonProperty("Revision")]
	private int revision;

	public NetworkGuildBossRevision()
	{
	}

	public NetworkGuildBossRevision(int type, int revision)
	{
	}
}
