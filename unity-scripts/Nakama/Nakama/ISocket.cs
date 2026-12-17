using System;
using System.Threading.Tasks;

namespace Nakama;

public interface ISocket
{
	bool IsConnected { get; }

	event Action Closed;

	event Action Connected;

	event Action<IApiChannelMessage> ReceivedChannelMessage;

	event Action<IChannelPresenceEvent> ReceivedChannelPresence;

	Task CloseAsync();

	Task ConnectAsync(ISession session, bool appearOnline = false, int connectTimeout = 30, string langTag = "en");

	Task<IChannel> JoinChatAsync(string target, ChannelType type, bool persistence = false, bool hidden = false);

	Task<IChannelMessageAck> WriteChatMessageAsync(string channelId, string content);
}
