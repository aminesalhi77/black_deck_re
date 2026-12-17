namespace BlackDeck;

public sealed class DelegateString : MulticastDelegate
{

	public DelegateString(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(string message, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	[NullableContext(1)]
	public override void Invoke(string message) { }

}

