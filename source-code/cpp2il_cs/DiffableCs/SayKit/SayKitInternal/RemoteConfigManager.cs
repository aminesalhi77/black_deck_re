namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
internal class RemoteConfigManager
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		[Nullable(0)]
		public string networkError; //Field offset: 0x10
		[Nullable(0)]
		public string backupListJson; //Field offset: 0x18
		[Nullable(0)]
		public Task task; //Field offset: 0x20

		public <>c__DisplayClass10_0() { }

		internal void <DownloadConfigV3>b__0(string data, string error) { }

		internal bool <DownloadConfigV3>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <DownloadConfigV3>d__10 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public RemoteConfigManager <>4__this; //Field offset: 0x20
		[Nullable(0)]
		private <>c__DisplayClass10_0 <>8__1; //Field offset: 0x28
		private long <startTimestamp>5__2; //Field offset: 0x30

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
		public <DownloadConfigV3>d__10(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class <RequestRemoteConfigUpdate>d__9 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public RemoteConfigManager <>4__this; //Field offset: 0x20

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
		public <RequestRemoteConfigUpdate>d__9(int <>1__state) { }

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

	[CompilerGenerated]
	private static readonly RemoteConfigManager <Instance>k__BackingField; //Field offset: 0x0
	public bool Initialized; //Field offset: 0x10
	private bool _shouldInitLocal; //Field offset: 0x11
	public RemoteConfig Config; //Field offset: 0x18

	public static RemoteConfigManager Instance
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	private static RemoteConfigManager() { }

	public RemoteConfigManager() { }

	public void ConfigInitialized(string data) { }

	[IteratorStateMachine(typeof(<DownloadConfigV3>d__10))]
	private IEnumerator DownloadConfigV3() { }

	[CompilerGenerated]
	public static RemoteConfigManager get_Instance() { }

	private static string GetCachePath() { }

	private string GetUrl() { }

	public void InitializeLocalConfig(string appKey, string version) { }

	[IteratorStateMachine(typeof(<RequestRemoteConfigUpdate>d__9))]
	public IEnumerator RequestRemoteConfigUpdate() { }

}

