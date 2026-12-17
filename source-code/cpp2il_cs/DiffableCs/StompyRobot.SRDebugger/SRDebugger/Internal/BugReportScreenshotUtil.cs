namespace SRDebugger.Internal;

[Nullable(0)]
[NullableContext(1)]
public class BugReportScreenshotUtil
{
	[CompilerGenerated]
	private sealed class <ScreenshotCaptureCo>d__1 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18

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
		public <ScreenshotCaptureCo>d__1(int <>1__state) { }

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

	public static Byte[] ScreenshotData; //Field offset: 0x0

	public BugReportScreenshotUtil() { }

	[IteratorStateMachine(typeof(<ScreenshotCaptureCo>d__1))]
	public static IEnumerator ScreenshotCaptureCo() { }

}

