namespace System.Net;

public abstract class TransportContext
{

	protected TransportContext() { }

	public abstract ChannelBinding GetChannelBinding(ChannelBindingKind kind) { }

	public override IEnumerable<TokenBinding> GetTlsTokenBindings() { }

}

