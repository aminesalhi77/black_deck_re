using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkChatMessageContentTransfer
{
	[JsonProperty("transfer_id")]
	private string transferId;

	[JsonProperty("transfer_username")]
	private string transferUsername;

	[JsonIgnore]
	public string TransferId => null;

	[JsonIgnore]
	public string TransferUsername => null;
}
