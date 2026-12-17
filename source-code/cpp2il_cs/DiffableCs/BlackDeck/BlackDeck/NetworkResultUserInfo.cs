namespace BlackDeck;

public class NetworkResultUserInfo : NetworkBackendResult
{
	[Nullable(1)]
	public NetworkUserInfo UserInfo; //Field offset: 0x48

	public NetworkResultUserInfo() { }

}

