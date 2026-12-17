namespace SayKitInternal;

public class FpsCounter
{
	[CompilerGenerated]
	private sealed class <ReportFpsRoutine>d__8 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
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
		public <ReportFpsRoutine>d__8(int <>1__state) { }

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

	public static int FreeMemory; //Field offset: 0x0
	private static int lastFrames; //Field offset: 0x4
	private static float lastTime; //Field offset: 0x8
	private static int memoryCounter; //Field offset: 0xC
	private static bool _appWasPaused; //Field offset: 0x10
	private static int _appFrameRate; //Field offset: 0x14

	private static FpsCounter() { }

	public FpsCounter() { }

	public static void OnApplicationPause(bool pauseStatus) { }

	public static void ReportFps() { }

	[IteratorStateMachine(typeof(<ReportFpsRoutine>d__8))]
	[NullableContext(1)]
	public static IEnumerator ReportFpsRoutine() { }

	public static void Update() { }

}

