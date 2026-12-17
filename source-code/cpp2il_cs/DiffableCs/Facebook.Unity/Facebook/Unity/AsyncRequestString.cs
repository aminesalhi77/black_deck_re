namespace Facebook.Unity;

internal class AsyncRequestString : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <Start>d__9 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public AsyncRequestString <>4__this; //Field offset: 0x20
		private UnityWebRequestAsyncOperation <webRequestOperation>5__2; //Field offset: 0x28

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <Start>d__9(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private Uri url; //Field offset: 0x20
	private HttpMethod method; //Field offset: 0x28
	private IDictionary<String, String> formData; //Field offset: 0x30
	private WWWForm query; //Field offset: 0x38
	private FacebookDelegate<IGraphResult> callback; //Field offset: 0x40

	public AsyncRequestString() { }

	internal static void Get(Uri url, Dictionary<String, String> formData = null, FacebookDelegate<IGraphResult> callback = null) { }

	internal static void Post(Uri url, Dictionary<String, String> formData = null, FacebookDelegate<IGraphResult> callback = null) { }

	internal static void Request(Uri url, HttpMethod method, WWWForm query = null, FacebookDelegate<IGraphResult> callback = null) { }

	internal static void Request(Uri url, HttpMethod method, IDictionary<String, String> formData = null, FacebookDelegate<IGraphResult> callback = null) { }

	internal AsyncRequestString SetCallback(FacebookDelegate<IGraphResult> callback) { }

	internal AsyncRequestString SetFormData(IDictionary<String, String> formData) { }

	internal AsyncRequestString SetMethod(HttpMethod method) { }

	internal AsyncRequestString SetQuery(WWWForm query) { }

	internal AsyncRequestString SetUrl(Uri url) { }

	internal IEnumerator Start() { }

}

