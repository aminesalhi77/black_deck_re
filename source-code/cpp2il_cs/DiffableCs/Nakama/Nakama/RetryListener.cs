namespace Nakama;

public sealed class RetryListener : MulticastDelegate
{

	public RetryListener(object object, IntPtr method) { }

	public override void Invoke(int numRetry, Retry retry) { }

}

