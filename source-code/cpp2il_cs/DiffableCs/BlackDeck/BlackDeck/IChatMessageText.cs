namespace BlackDeck;

public interface IChatMessageText : IChatMessage, IBaseChatMessage
{

	[Nullable(1)]
	public string MessageText
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	[NullableContext(1)]
	public string get_MessageText() { }

}

