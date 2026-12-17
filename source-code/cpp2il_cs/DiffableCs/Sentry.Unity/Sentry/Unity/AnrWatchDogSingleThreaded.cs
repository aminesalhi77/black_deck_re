namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(1)]
internal class AnrWatchDogSingleThreaded : AnrWatchDog
{
	[CompilerGenerated]
	private sealed class <UpdateUiStatus>d__4 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public AnrWatchDogSingleThreaded <>4__this; //Field offset: 0x20
		[Nullable(0)]
		private WaitForSecondsRealtime <waitForSeconds>5__2; //Field offset: 0x28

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
		public <UpdateUiStatus>d__4(int <>1__state) { }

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

	private readonly Stopwatch _watch; //Field offset: 0x38
	private bool _stop; //Field offset: 0x40

	internal AnrWatchDogSingleThreaded(IDiagnosticLogger logger, SentryMonoBehaviour monoBehaviour, TimeSpan detectionTimeout) { }

	internal virtual void Stop(bool wait = false) { }

	[IteratorStateMachine(typeof(<UpdateUiStatus>d__4))]
	private IEnumerator UpdateUiStatus() { }

}

