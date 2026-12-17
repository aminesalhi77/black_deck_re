namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkResultGuildSearch : NetworkBackendResult
{
	public List<NetworkGuildInfo> Guilds; //Field offset: 0x48
	public string Cursor; //Field offset: 0x50
	public bool ResetOpen; //Field offset: 0x58
	public bool ResetLangTag; //Field offset: 0x59

	public NetworkResultGuildSearch() { }

}

