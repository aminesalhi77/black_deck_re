namespace PlayFab.Public;

[Nullable(0)]
[NullableContext(1)]
public abstract class PlayFabLoggerBase : IPlayFabLogger
{
	[CompilerGenerated]
	private sealed class <RegisterLogger>d__23 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public PlayFabLoggerBase <>4__this; //Field offset: 0x20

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
		public <RegisterLogger>d__23(int <>1__state) { }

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

	private static readonly StringBuilder Sb; //Field offset: 0x0
	private const int LOG_CACHE_INTERVAL_MS = 10000; //Field offset: 0x0
	private static readonly TimeSpan _threadKillTimeout; //Field offset: 0x8
	private readonly Queue<String> LogMessageQueue; //Field offset: 0x10
	private Thread _writeLogThread; //Field offset: 0x18
	private readonly object _threadLock; //Field offset: 0x20
	private DateTime _threadKillTime; //Field offset: 0x28
	private bool _isApplicationPlaying; //Field offset: 0x30
	private int _pendingLogsCount; //Field offset: 0x34
	[CompilerGenerated]
	private IPAddress <ip>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private int <port>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private string <url>k__BackingField; //Field offset: 0x48

	public override IPAddress ip
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override int port
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override string url
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private static PlayFabLoggerBase() { }

	protected PlayFabLoggerBase() { }

	private void ActivateThreadWorker() { }

	protected abstract void BeginUploadLog() { }

	protected abstract void EndUploadLog() { }

	[CompilerGenerated]
	public override IPAddress get_ip() { }

	[CompilerGenerated]
	public override int get_port() { }

	[CompilerGenerated]
	public override string get_url() { }

	private void HandleUnityLog(string message, string stacktrace, LogType type) { }

	public override void OnDestroy() { }

	public override void OnDisable() { }

	public override void OnEnable() { }

	[IteratorStateMachine(typeof(<RegisterLogger>d__23))]
	private IEnumerator RegisterLogger() { }

	[CompilerGenerated]
	public override void set_ip(IPAddress value) { }

	[CompilerGenerated]
	public override void set_port(int value) { }

	[CompilerGenerated]
	public override void set_url(string value) { }

	protected abstract void UploadLog(string message) { }

	private void WriteLogThreadWorker() { }

}

