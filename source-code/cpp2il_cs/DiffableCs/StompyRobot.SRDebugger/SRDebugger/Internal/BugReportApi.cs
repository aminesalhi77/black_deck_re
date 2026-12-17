namespace SRDebugger.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class BugReportApi : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <Submit>d__9 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public BugReportApi <>4__this; //Field offset: 0x20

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
		public <Submit>d__9(int <>1__state) { }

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

	private string _apiKey; //Field offset: 0x20
	private BugReport _bugReport; //Field offset: 0x28
	private bool _isBusy; //Field offset: 0x30
	private UnityWebRequest _webRequest; //Field offset: 0x38
	private Action<BugReportSubmitResult> _onComplete; //Field offset: 0x40
	private IProgress<Single> _progress; //Field offset: 0x48

	public BugReportApi() { }

	private static string BuildJsonRequest(BugReport report) { }

	private static List<List`1<String>> CreateConsoleDump() { }

	private void Init(BugReport report, string apiKey, Action<BugReportSubmitResult> onComplete, IProgress<Single> progress) { }

	private void SetCompletionState(BugReportSubmitResult result) { }

	public static void Submit(BugReport report, string apiKey, Action<BugReportSubmitResult> onComplete, IProgress<Single> progress) { }

	[IteratorStateMachine(typeof(<Submit>d__9))]
	private IEnumerator Submit() { }

	private void Update() { }

}

