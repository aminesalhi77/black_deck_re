namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkGuildCallerUserState
{
	[JsonProperty("IsRequest")]
	private bool isRequest; //Field offset: 0x10
	[JsonProperty("Ban")]
	private NetworkGuildBan ban; //Field offset: 0x18

	[JsonIgnore]
	public NetworkGuildBan Ban
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public bool IsRequest
	{
		 get { } //Length: 8
	}

	public NetworkGuildCallerUserState() { }

	public virtual bool Equals(object obj) { }

	public NetworkGuildBan get_Ban() { }

	public bool get_IsRequest() { }

}

