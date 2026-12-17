namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(1)]
internal class UnityWebRequestTransport : HttpTransportBase
{
	[CompilerGenerated]
	private sealed class <SendEnvelopeAsync>d__2 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public UnityWebRequestTransport <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public Envelope envelope; //Field offset: 0x28
		[Nullable(0)]
		private Envelope <processedEnvelope>5__2; //Field offset: 0x30
		[Nullable(0)]
		private UnityWebRequest <www>5__3; //Field offset: 0x38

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
		public <SendEnvelopeAsync>d__2(int <>1__state) { }

		private void <>m__Finally1() { }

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

	private readonly SentryUnityOptions _options; //Field offset: 0x40

	public UnityWebRequestTransport(SentryUnityOptions options) { }

	private UnityWebRequest CreateWebRequest(HttpRequestMessage message) { }

	private HttpResponseMessage GetResponse(UnityWebRequest www) { }

	[IteratorStateMachine(typeof(<SendEnvelopeAsync>d__2))]
	internal IEnumerator SendEnvelopeAsync(Envelope envelope) { }

}

