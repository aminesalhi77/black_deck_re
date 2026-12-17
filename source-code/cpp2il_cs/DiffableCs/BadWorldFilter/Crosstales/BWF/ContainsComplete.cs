namespace Crosstales.BWF;

public sealed class ContainsComplete : MulticastDelegate
{

	public ContainsComplete(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(string originalText, bool containsBadWords, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	[NullableContext(1)]
	public override void Invoke(string originalText, bool containsBadWords) { }

}

