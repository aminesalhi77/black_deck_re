namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class DebugService
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		[Nullable(0)]
		public string requestError; //Field offset: 0x10
		[Nullable(0)]
		public string versionListJson; //Field offset: 0x18
		[Nullable(0)]
		public Task task; //Field offset: 0x20

		public <>c__DisplayClass26_0() { }

		internal void <DownloadVersionList>b__0(string data, string error) { }

		internal bool <DownloadVersionList>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		public bool needToUpdate; //Field offset: 0x10
		[Nullable(0)]
		public Task task; //Field offset: 0x18

		public <>c__DisplayClass27_0() { }

		internal void <CheckConfigVersion>b__0(int httpStatusCode, string error) { }

		internal bool <CheckConfigVersion>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_0
	{
		[Nullable(0)]
		public string requestError; //Field offset: 0x10
		[Nullable(0)]
		public string backupListJson; //Field offset: 0x18
		[Nullable(0)]
		public Task task; //Field offset: 0x20

		public <>c__DisplayClass28_0() { }

		internal void <RemoteConfigInitRoutine>b__0(string data, string error) { }

		internal bool <RemoteConfigInitRoutine>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <CheckConfigVersion>d__27 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public DebugService <>4__this; //Field offset: 0x20
		[Nullable(0)]
		private <>c__DisplayClass27_0 <>8__1; //Field offset: 0x28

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
		public <CheckConfigVersion>d__27(int <>1__state) { }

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
	private sealed class <DownloadVersionList>d__26 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public DebugService <>4__this; //Field offset: 0x20
		[Nullable(0)]
		private <>c__DisplayClass26_0 <>8__1; //Field offset: 0x28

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
		public <DownloadVersionList>d__26(int <>1__state) { }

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
	private sealed class <ReloadRemoteConfig>d__25 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public DebugService <>4__this; //Field offset: 0x20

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
		public <ReloadRemoteConfig>d__25(int <>1__state) { }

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
	private sealed class <RemoteConfigInitRoutine>d__28 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		private <>c__DisplayClass28_0 <>8__1; //Field offset: 0x20
		[Nullable(0)]
		private string <cachePath>5__2; //Field offset: 0x28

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
		public <RemoteConfigInitRoutine>d__28(int <>1__state) { }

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
	private static readonly DebugService <Instance>k__BackingField; //Field offset: 0x0
	public static string UnityExceptionContext; //Field offset: 0x8
	private int _lastExceptionEventTimestamp; //Field offset: 0x10
	public bool RewardedDisabled; //Field offset: 0x14
	public bool InterstitialDisabled; //Field offset: 0x15
	public bool BannerDisabled; //Field offset: 0x16
	public bool ReloadConfigEnabled; //Field offset: 0x17
	private Gyroscope _gyroscope; //Field offset: 0x18
	private long _lastGyroscopeCheckTimestampMs; //Field offset: 0x20
	private Quaternion _prevGyroscopeAttitude; //Field offset: 0x28
	private bool _gyroscopeRotateMistake; //Field offset: 0x38
	private int _gyroscopeRotateCount; //Field offset: 0x3C
	public List<SayKitVersionDTO> VersionList; //Field offset: 0x40
	private string _selectedDebugVersion; //Field offset: 0x48
	private bool _manualRequestCall; //Field offset: 0x50
	private readonly int _requestTimeout; //Field offset: 0x54
	public long startInitTimeStamp; //Field offset: 0x58
	public readonly SayKitAdsInfoBuffer<SayKitAdInfo> SayKitAdsInfoBuffer; //Field offset: 0x60

	public static DebugService Instance
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	private static DebugService() { }

	public DebugService() { }

	public void AddAdInfo(string adTime, string adType, string adNetwork, string creativeId) { }

	public void ChangeConfigVersion(string version) { }

	[IteratorStateMachine(typeof(<CheckConfigVersion>d__27))]
	private IEnumerator CheckConfigVersion() { }

	[IteratorStateMachine(typeof(<DownloadVersionList>d__26))]
	public IEnumerator DownloadVersionList() { }

	[CompilerGenerated]
	public static DebugService get_Instance() { }

	private string GetVersion() { }

	public void InitDebugService() { }

	public void LogExceptionCallback(string condition, string stackTrace, LogType type) { }

	private void LogExceptionCallbackBase(string condition, string stackTrace, LogType type, string extra = "") { }

	[IteratorStateMachine(typeof(<ReloadRemoteConfig>d__25))]
	public IEnumerator ReloadRemoteConfig() { }

	[IteratorStateMachine(typeof(<RemoteConfigInitRoutine>d__28))]
	private IEnumerator RemoteConfigInitRoutine() { }

	private string TrimExtraString(string extra) { }

	public void Update() { }

	private void UpdateGyroData() { }

}

