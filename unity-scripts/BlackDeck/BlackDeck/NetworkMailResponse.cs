using System.Collections.Generic;

namespace BlackDeck;

public class NetworkMailResponse : INetworkResult
{
	public List<NetworkMail> Mails;

	public bool IsOk { get; set; }
}
