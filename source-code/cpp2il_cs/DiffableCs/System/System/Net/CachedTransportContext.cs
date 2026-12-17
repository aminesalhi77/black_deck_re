namespace System.Net;

internal class CachedTransportContext : TransportContext
{
	private ChannelBinding binding; //Field offset: 0x10

	internal CachedTransportContext(ChannelBinding binding) { }

	public virtual ChannelBinding GetChannelBinding(ChannelBindingKind kind) { }

}

