namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkChatMessageContentInitiator
{
	[JsonProperty("initiator_id")]
	private string initiatorId; //Field offset: 0x10
	[JsonProperty("initiator_username")]
	private string initiatorUsername; //Field offset: 0x18

	[JsonIgnore]
	public string InitiatorId
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string InitiatorUsername
	{
		 get { } //Length: 8
	}

	public NetworkChatMessageContentInitiator() { }

	public string get_InitiatorId() { }

	public string get_InitiatorUsername() { }

}

