namespace BlackDeck.UI;

public abstract class BaseMessagePanel : PoolElement
{
	public IBaseChatMessage ChatMessage { get; private set; }

	public virtual void Setup(IBaseChatMessage chatMessage)
	{
	}

	public abstract float GetHeight(IBaseChatMessage chatMessage);
}
