namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkChatMessageContentGuildChampions
{
	[JsonProperty("champions")]
	private List<NetworkGuildWarChampion> champions; //Field offset: 0x10
	[JsonProperty("is_remove")]
	private bool isRemove; //Field offset: 0x18

	[JsonIgnore]
	public IReadOnlyList<NetworkGuildWarChampion> Champions
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public bool IsRemove
	{
		 get { } //Length: 8
	}

	public NetworkChatMessageContentGuildChampions() { }

	public IReadOnlyList<NetworkGuildWarChampion> get_Champions() { }

	public bool get_IsRemove() { }

}

