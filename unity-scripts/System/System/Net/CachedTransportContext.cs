using System.Security.Authentication.ExtendedProtection;

namespace System.Net;

internal class CachedTransportContext : TransportContext
{
	private ChannelBinding binding;

	internal CachedTransportContext(ChannelBinding binding)
	{
	}

	public override ChannelBinding GetChannelBinding(ChannelBindingKind kind)
	{
		return null;
	}
}
