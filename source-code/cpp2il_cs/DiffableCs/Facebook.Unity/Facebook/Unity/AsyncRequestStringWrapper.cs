namespace Facebook.Unity;

internal class AsyncRequestStringWrapper : IAsyncRequestStringWrapper
{

	public AsyncRequestStringWrapper() { }

	public override void Request(Uri url, HttpMethod method, IDictionary<String, String> formData = null, FacebookDelegate<IGraphResult> callback = null) { }

	public override void Request(Uri url, HttpMethod method, WWWForm query = null, FacebookDelegate<IGraphResult> callback = null) { }

}

