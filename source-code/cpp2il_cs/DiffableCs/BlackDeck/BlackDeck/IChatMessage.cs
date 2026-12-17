namespace BlackDeck;

[NullableContext(1)]
public interface IChatMessage : IBaseChatMessage
{

	public NetworkUserInfo UserInfo
	{
		 get { } //Length: 0
	}

	public NetworkUserInfo get_UserInfo() { }

}

