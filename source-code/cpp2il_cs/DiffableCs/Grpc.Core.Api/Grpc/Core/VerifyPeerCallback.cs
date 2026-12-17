namespace Grpc.Core;

public sealed class VerifyPeerCallback : MulticastDelegate
{

	public VerifyPeerCallback(object object, IntPtr method) { }

	[NullableContext(1)]
	public override bool Invoke(VerifyPeerContext context) { }

}

