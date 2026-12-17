namespace Crosstales.BWF;

public sealed class ReplaceAllComplete : MulticastDelegate
{

	public ReplaceAllComplete(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(string originalText, string cleanText, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	[NullableContext(1)]
	public override void Invoke(string originalText, string cleanText) { }

}

