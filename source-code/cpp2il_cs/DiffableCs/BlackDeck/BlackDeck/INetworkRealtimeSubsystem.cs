namespace BlackDeck;

[NullableContext(1)]
public interface INetworkRealtimeSubsystem
{

	public bool IsConnected
	{
		 get { } //Length: 0
	}

	public ISocket Socket
	{
		 get { } //Length: 0
	}

	public void Connect(bool isLocksGuilds) { }

	public void Disconnect() { }

	public bool get_IsConnected() { }

	public ISocket get_Socket() { }

	public void SetEnable(bool isEnable, bool isLocksGuilds) { }

}

