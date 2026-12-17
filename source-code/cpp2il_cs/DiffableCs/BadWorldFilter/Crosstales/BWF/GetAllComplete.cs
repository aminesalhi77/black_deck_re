namespace Crosstales.BWF;

public sealed class GetAllComplete : MulticastDelegate
{

	public GetAllComplete(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(string originalText, List<String> badWords, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	[NullableContext(1)]
	public override void Invoke(string originalText, List<String> badWords) { }

}

