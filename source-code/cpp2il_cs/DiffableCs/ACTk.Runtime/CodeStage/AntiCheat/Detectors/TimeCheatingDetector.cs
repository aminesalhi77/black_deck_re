namespace CodeStage.AntiCheat.Detectors;

[AddComponentMenu("Code Stage/Anti-Cheat Toolkit/Time Cheating Detector")]
[DisallowMultipleComponent]
[HelpURL("http://codestage.net/uas_files/actk/api/class_code_stage_1_1_anti_cheat_1_1_detectors_1_1_time_cheating_detector.html")]
[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class TimeCheatingDetector : ACTkDetectorBase<TimeCheatingDetector>
{
	[CompilerGenerated]
	private sealed class <CheckForCheat>d__69 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public TimeCheatingDetector <>4__this; //Field offset: 0x20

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
		public <CheckForCheat>d__69(int <>1__state) { }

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
	private sealed class <ForceCheckEnumerator>d__60 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public TimeCheatingDetector <>4__this; //Field offset: 0x20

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
		public <ForceCheckEnumerator>d__60(int <>1__state) { }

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
	private struct <ForceCheckTask>d__61 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<CheckResult> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public TimeCheatingDetector <>4__this; //Field offset: 0x20
		private TaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <GetOnlineTimeCoroutine>d__51 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public string url; //Field offset: 0x20
		[Nullable(0)]
		public OnlineTimeCallback callback; //Field offset: 0x28
		public RequestMethod method; //Field offset: 0x30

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
		public <GetOnlineTimeCoroutine>d__51(int <>1__state) { }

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
	private sealed class <GetOnlineTimeCoroutine>d__52 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public Uri uri; //Field offset: 0x20
		public RequestMethod method; //Field offset: 0x28
		[Nullable(0)]
		public OnlineTimeCallback callback; //Field offset: 0x30
		private OnlineTimeResult <result>5__2; //Field offset: 0x38
		[Nullable(0)]
		private UnityWebRequest <wr>5__3; //Field offset: 0x60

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
		public <GetOnlineTimeCoroutine>d__52(int <>1__state) { }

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

	[CompilerGenerated]
	private struct <GetOnlineTimeTask>d__53 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<OnlineTimeResult> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string url; //Field offset: 0x20
		public RequestMethod method; //Field offset: 0x28
		[Nullable(0)]
		private TaskAwaiter<OnlineTimeResult> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetOnlineTimeTask>d__54 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<OnlineTimeResult> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Uri uri; //Field offset: 0x20
		public RequestMethod method; //Field offset: 0x28
		private OnlineTimeResult <result>5__2; //Field offset: 0x30
		private TaskAwaiter <>u__1; //Field offset: 0x58
		[Nullable(0)]
		private UnityWebRequest <wr>5__3; //Field offset: 0x60
		[Nullable(0)]
		private UnityWebRequestAsyncOperation <asyncOperation>5__4; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[NullableContext(0)]
	internal enum CheckResult
	{
		Unknown = 0,
		CheckPassed = 5,
		WrongTimeDetected = 10,
		CheatDetected = 15,
		Error = 100,
	}

	[NullableContext(0)]
	internal enum ErrorKind
	{
		NoError = 0,
		IncorrectUri = 3,
		OnlineTimeError = 5,
		NotStarted = 10,
		AlreadyCheckingForCheat = 15,
		Unknown = 100,
	}

	[NullableContext(0)]
	internal sealed class OnlineTimeCallback : MulticastDelegate
	{

		public OnlineTimeCallback(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(OnlineTimeResult result, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(OnlineTimeResult result) { }

	}

	[Nullable(0)]
	internal struct OnlineTimeResult
	{
		[Obsolete("Please use Success property instead")]
		public bool success; //Field offset: 0x0
		[Obsolete("Please use Error property instead")]
		public string error; //Field offset: 0x8
		[Obsolete("Please use ErrorResponseCode property instead")]
		public long errorResponseCode; //Field offset: 0x10
		[Obsolete("Please use OnlineSecondsUtc property instead")]
		public double onlineSecondsUtc; //Field offset: 0x18
		[Obsolete("Please use OnlineDateTimeUtc property instead")]
		public DateTime onlineDateTimeUtc; //Field offset: 0x20

		public string Error
		{
			 get { } //Length: 8
		}

		public long ErrorResponseCode
		{
			 get { } //Length: 8
		}

		public DateTime OnlineDateTimeUtc
		{
			 get { } //Length: 8
		}

		public double OnlineSecondsUtc
		{
			 get { } //Length: 8
		}

		public bool Success
		{
			 get { } //Length: 8
		}

		public string get_Error() { }

		public long get_ErrorResponseCode() { }

		public DateTime get_OnlineDateTimeUtc() { }

		public double get_OnlineSecondsUtc() { }

		public bool get_Success() { }

		internal void SetError(string errorText, long responseCode = -1) { }

		internal void SetTime(double secondsUtc, DateTime dateTimeUtc) { }

		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal enum RequestMethod
	{
		Head = 0,
		Get = 1,
	}

	[NullableContext(0)]
	internal sealed class TimeCheatingDetectorEventHandler : MulticastDelegate
	{

		public TimeCheatingDetectorEventHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(CheckResult result, ErrorKind error, string log, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(CheckResult result, ErrorKind error, string log) { }

	}

	public const string ComponentName = "Time Cheating Detector"; //Field offset: 0x0
	private const string FinalLogPrefix = "[ACTk] Time Cheating Detector: "; //Field offset: 0x0
	private const int DefaultTimeoutSeconds = 10; //Field offset: 0x0
	private static readonly WaitForEndOfFrame CachedEndOfFrame; //Field offset: 0x0
	private static bool gettingOnlineTime; //Field offset: 0x8
	private static int sdkLevel; //Field offset: 0xC
	[CompilerGenerated]
	private TimeCheatingDetectorEventHandler CheatChecked; //Field offset: 0x50
	[Header("Request settings")]
	[SerializeField]
	[Tooltip("Absolute URL which will return correct datetime in response headers (you may use popular web servers like google.com, microsoft.com etc.).")]
	private string requestUrl; //Field offset: 0x58
	[Tooltip("Method to use for url request. Use Head method if possible and fall back to get if server does not reply or block head requests.")]
	public RequestMethod requestMethod; //Field offset: 0x60
	[Tooltip("Online time request timeout in seconds.")]
	public int timeoutSeconds; //Field offset: 0x64
	[Header("Settings in minutes")]
	[Range(0, 60)]
	[Tooltip("Time (in minutes) between detector checks.")]
	public float interval; //Field offset: 0x68
	[FormerlySerializedAs("threshold")]
	[Range(10, 180)]
	[Tooltip("Maximum allowed difference between subsequent measurements, in minutes.")]
	public int realCheatThreshold; //Field offset: 0x6C
	[Range(1, 180)]
	[Tooltip("Maximum allowed difference between local and online time, in minutes.")]
	public int wrongTimeThreshold; //Field offset: 0x70
	[Tooltip("Ignore case when time changes to be in sync with online correct time. Wrong time threshold is taken into account.")]
	public bool ignoreSetCorrectTime; //Field offset: 0x74
	[CompilerGenerated]
	private ErrorKind <LastError>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private CheckResult <LastResult>k__BackingField; //Field offset: 0x7C
	[CompilerGenerated]
	private bool <IsCheckingForCheat>k__BackingField; //Field offset: 0x80
	private readonly string onlineOfflineDifferencePrefsKey; //Field offset: 0x88
	private Uri cachedUri; //Field offset: 0x90
	private TimeCheatingDetectorEventHandler cheatChecked; //Field offset: 0x98
	private float timeElapsed; //Field offset: 0xA0
	private bool updateAfterPause; //Field offset: 0xA4
	private double lastOnlineSecondsUtc; //Field offset: 0xA8
	private string _log; //Field offset: 0xB0
	[CompilerGenerated]
	private Action<ErrorKind> Error; //Field offset: 0xB8
	[CompilerGenerated]
	private Action CheckPassed; //Field offset: 0xC0
	[Obsolete("Use wrongTimeThreshold instead.", True)]
	public int threshold; //Field offset: 0xC8
	[Obsolete("Use requestUrl instead", True)]
	public string timeServer; //Field offset: 0xD0

	public event TimeCheatingDetectorEventHandler CheatChecked
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	[Obsolete("Please use CheatChecked event instead", True)]
	public event Action CheckPassed
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	[Obsolete("Please use CheatChecked event instead", True)]
	public event Action<ErrorKind> Error
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public private bool IsCheckingForCheat
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public private ErrorKind LastError
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private CheckResult LastResult
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public string RequestUrl
	{
		 get { } //Length: 8
		 set { } //Length: 208
	}

	private static TimeCheatingDetector() { }

	public TimeCheatingDetector() { }

	[CompilerGenerated]
	public void add_CheatChecked(TimeCheatingDetectorEventHandler value) { }

	[CompilerGenerated]
	public void add_CheckPassed(Action value) { }

	[CompilerGenerated]
	public void add_Error(Action<ErrorKind> value) { }

	public static TimeCheatingDetector AddToSceneOrGetExisting() { }

	[IteratorStateMachine(typeof(<CheckForCheat>d__69))]
	private IEnumerator CheckForCheat() { }

	protected virtual bool DetectorHasCallbacks() { }

	public static void Dispose() { }

	private static void FillRequestResult(UnityWebRequest request, ref OnlineTimeResult result) { }

	public bool ForceCheck() { }

	[IteratorStateMachine(typeof(<ForceCheckEnumerator>d__60))]
	public IEnumerator ForceCheckEnumerator() { }

	[AsyncStateMachine(typeof(<ForceCheckTask>d__61))]
	public Task<CheckResult> ForceCheckTask() { }

	[CompilerGenerated]
	public bool get_IsCheckingForCheat() { }

	[CompilerGenerated]
	public ErrorKind get_LastError() { }

	[CompilerGenerated]
	public CheckResult get_LastResult() { }

	public string get_RequestUrl() { }

	private static int GetAndroidSDKLevel() { }

	protected virtual string GetComponentName() { }

	private double GetLocalSecondsUtc() { }

	[Obsolete("Please use GetOnlineTimeCoroutine or GetOnlineTimeTask instead", True)]
	public static double GetOnlineTime(string server) { }

	[IteratorStateMachine(typeof(<GetOnlineTimeCoroutine>d__52))]
	public static IEnumerator GetOnlineTimeCoroutine(Uri uri, OnlineTimeCallback callback, RequestMethod method = 0) { }

	[IteratorStateMachine(typeof(<GetOnlineTimeCoroutine>d__51))]
	public static IEnumerator GetOnlineTimeCoroutine(string url, OnlineTimeCallback callback, RequestMethod method = 0) { }

	[AsyncStateMachine(typeof(<GetOnlineTimeTask>d__53))]
	public static Task<OnlineTimeResult> GetOnlineTimeTask(string url, RequestMethod method = 0) { }

	[AsyncStateMachine(typeof(<GetOnlineTimeTask>d__54))]
	public static Task<OnlineTimeResult> GetOnlineTimeTask(Uri uri, RequestMethod method = 0) { }

	private static UnityWebRequest GetWebRequest(Uri uri, RequestMethod method) { }

	protected virtual bool Init(TimeCheatingDetector instance, string detectorName) { }

	private void OnApplicationPause(bool pauseStatus) { }

	private void OnOnlineTimeReceived(OnlineTimeResult result) { }

	protected virtual void PauseDetector() { }

	[CompilerGenerated]
	public void remove_CheatChecked(TimeCheatingDetectorEventHandler value) { }

	[CompilerGenerated]
	public void remove_CheckPassed(Action value) { }

	[CompilerGenerated]
	public void remove_Error(Action<ErrorKind> value) { }

	private void ReportCheckResult() { }

	[CompilerGenerated]
	private void set_IsCheckingForCheat(bool value) { }

	[CompilerGenerated]
	private void set_LastError(ErrorKind value) { }

	[CompilerGenerated]
	private void set_LastResult(CheckResult value) { }

	public void set_RequestUrl(string value) { }

	[Obsolete("Please use Instance.Error event instead.", True)]
	public static void SetErrorCallback(Action<ErrorKind> errorCallback) { }

	[Obsolete("Please use StartDetection(int, ...) instead.", True)]
	public static void StartDetection(Action detectionCallback, Action<ErrorKind> errorCallback, int interval) { }

	public static TimeCheatingDetector StartDetection(TimeCheatingDetectorEventHandler cheatCheckedEventHandler = null) { }

	public static TimeCheatingDetector StartDetection(float intervalMinutes, TimeCheatingDetectorEventHandler cheatCheckedEventHandler = null) { }

	[Obsolete("Please use other overloads of this method instead", True)]
	public static void StartDetection(float interval, Action detectionCallback, Action<ErrorKind> errorCallback, Action checkPassedCallback) { }

	[Obsolete("Please use StartDetection(int, ...) instead.", True)]
	public static void StartDetection(Action detectionCallback, int interval) { }

	protected virtual void StartDetectionAutomatically() { }

	private TimeCheatingDetector StartDetectionInternal(float checkInterval, TimeCheatingDetectorEventHandler cheatCheckedEventHandler = null) { }

	public static void StopDetection() { }

	protected virtual void StopDetectionInternal() { }

	private static bool TryGetDate(string source, out DateTime date) { }

	private void Update() { }

	private static Uri UrlToUri(string url) { }

}

