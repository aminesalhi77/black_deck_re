namespace Nakama;

public sealed class TransientExceptionDelegate : MulticastDelegate
{

	public TransientExceptionDelegate(object object, IntPtr method) { }

	public override bool Invoke(Exception e) { }

}

