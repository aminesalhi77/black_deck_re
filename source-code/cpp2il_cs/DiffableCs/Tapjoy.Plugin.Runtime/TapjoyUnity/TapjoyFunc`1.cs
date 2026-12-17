namespace TapjoyUnity;

public sealed class TapjoyFunc : MulticastDelegate
{

	public TapjoyFunc`1(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

	public override TResult EndInvoke(IAsyncResult result) { }

	[NullableContext(1)]
	public override TResult Invoke() { }

}

