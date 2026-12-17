namespace GooglePlayGames.BasicApi.Nearby;

[NullableContext(1)]
public interface IMessageListener
{

	public void OnMessageReceived(string remoteEndpointId, Byte[] data, bool isReliableMessage) { }

	public void OnRemoteEndpointDisconnected(string remoteEndpointId) { }

}

