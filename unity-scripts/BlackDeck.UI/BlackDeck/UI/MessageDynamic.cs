using System;

namespace BlackDeck.UI;

public class MessageDynamic : ICustomCellSize, IEquatable<MessageDynamic>
{
	public IBaseChatMessage? ChatMessage { get; }

	public float CellSize { get; }

	public bool? IsLoading { get; }

	public MessageDynamic(IBaseChatMessage chatMessage, bool? isLoading = null)
	{
	}

	public bool Equals(MessageDynamic other)
	{
		return false;
	}
}
