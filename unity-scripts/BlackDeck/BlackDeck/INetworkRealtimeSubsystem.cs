using Nakama;

namespace BlackDeck;

public interface INetworkRealtimeSubsystem
{
	ISocket Socket { get; }

	bool IsConnected { get; }

	void SetEnable(bool isEnable, bool isLocksGuilds);

	void Connect(bool isLocksGuilds);

	void Disconnect();
}
