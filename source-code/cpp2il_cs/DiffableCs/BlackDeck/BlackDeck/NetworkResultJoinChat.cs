namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkResultJoinChat : NetworkBackendResult
{
	public string ChannelId; //Field offset: 0x48
	public IEnumerable<IUserPresence> Users; //Field offset: 0x50

	public NetworkResultJoinChat() { }

}

