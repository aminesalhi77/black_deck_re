namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkChatMessageContentGuildActions
{
	[JsonProperty("actions")]
	private List<NetworkGuildWarAction> actions; //Field offset: 0x10

	[JsonIgnore]
	public IReadOnlyList<NetworkGuildWarAction> Actions
	{
		 get { } //Length: 8
	}

	public NetworkChatMessageContentGuildActions() { }

	public IReadOnlyList<NetworkGuildWarAction> get_Actions() { }

}

