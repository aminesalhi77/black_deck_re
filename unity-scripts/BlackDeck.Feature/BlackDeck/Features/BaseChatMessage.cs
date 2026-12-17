using Nakama;

namespace BlackDeck.Features;

public abstract class BaseChatMessage : IBaseChatMessage
{
	private IApiChannelMessage _message;

	private long _createTimeTicks;

	public IApiChannelMessage Message => null;

	public NetworkChatMessage MessageInfo { get; }

	public long CreateTimeTicks => 0L;

	protected BaseChatMessage(IApiChannelMessage message, NetworkChatMessage messageInfo)
	{
	}

	public virtual void UpdateMessage(IApiChannelMessage newMessage)
	{
	}

	public virtual bool IsNeedRemoveMessageAfterUpdate()
	{
		return false;
	}

	private void SetMessage(IApiChannelMessage message)
	{
	}
}
