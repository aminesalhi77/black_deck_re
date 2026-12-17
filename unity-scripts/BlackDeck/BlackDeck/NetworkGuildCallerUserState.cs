using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkGuildCallerUserState
{
	[JsonProperty("IsRequest")]
	private bool isRequest;

	[JsonProperty("Ban")]
	private NetworkGuildBan ban;

	[JsonIgnore]
	public bool IsRequest => false;

	[JsonIgnore]
	public NetworkGuildBan Ban => null;

	public override bool Equals(object obj)
	{
		return false;
	}
}
