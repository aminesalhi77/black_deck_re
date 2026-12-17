namespace BlackDeck.Network;

[Nullable(0)]
[NullableContext(1)]
public class NetworkEventReceivedChannelPresence : INetworkEventReceivedChannelPresence, IEventBase
{
	[CompilerGenerated]
	private readonly IChannelPresenceEvent <Presence>k__BackingField; //Field offset: 0x10

	public override IChannelPresenceEvent Presence
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public NetworkEventReceivedChannelPresence(IChannelPresenceEvent presence) { }

	[CompilerGenerated]
	public override IChannelPresenceEvent get_Presence() { }

}

