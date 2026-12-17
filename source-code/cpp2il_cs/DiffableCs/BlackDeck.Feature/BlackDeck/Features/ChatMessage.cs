namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class ChatMessage : BaseChatMessage, IChatMessage, IBaseChatMessage
{
	[CompilerGenerated]
	private NetworkUserInfo <UserInfo>k__BackingField; //Field offset: 0x28

	public private override NetworkUserInfo UserInfo
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public ChatMessage(IApiChannelMessage message, NetworkChatMessage messageInfo, NetworkUserInfo userInfo) { }

	[CompilerGenerated]
	public override NetworkUserInfo get_UserInfo() { }

	[CompilerGenerated]
	private void set_UserInfo(NetworkUserInfo value) { }

	public void UpdateUserInfo(NetworkUserInfo userInfo) { }

}

