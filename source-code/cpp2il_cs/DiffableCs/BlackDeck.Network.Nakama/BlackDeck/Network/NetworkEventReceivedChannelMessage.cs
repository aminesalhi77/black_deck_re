namespace BlackDeck.Network;

[Nullable(0)]
[NullableContext(1)]
public class NetworkEventReceivedChannelMessage : INetworkEventReceivedChannelMessage, IEventBase
{
	[CompilerGenerated]
	private readonly IApiChannelMessage <Message>k__BackingField; //Field offset: 0x10

	public override IApiChannelMessage Message
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public NetworkEventReceivedChannelMessage(IApiChannelMessage message) { }

	[CompilerGenerated]
	public override IApiChannelMessage get_Message() { }

}

