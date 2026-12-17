namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkChatMessageContentTransfer
{
	[JsonProperty("transfer_id")]
	private string transferId; //Field offset: 0x10
	[JsonProperty("transfer_username")]
	private string transferUsername; //Field offset: 0x18

	[JsonIgnore]
	public string TransferId
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string TransferUsername
	{
		 get { } //Length: 8
	}

	public NetworkChatMessageContentTransfer() { }

	public string get_TransferId() { }

	public string get_TransferUsername() { }

}

