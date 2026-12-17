namespace PlayFab.Internal;

[Nullable(0)]
[NullableContext(1)]
public class PlayFabUnityHttp : ITransportPlugin, IPlayFabPlugin
{
	[CompilerGenerated]
	private sealed class <Post>d__12 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public CallRequestContainer reqContainer; //Field offset: 0x20
		[Nullable(0)]
		public PlayFabUnityHttp <>4__this; //Field offset: 0x28
		[Nullable(0)]
		private UnityWebRequest <www>5__2; //Field offset: 0x30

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
		public <Post>d__12(int <>1__state) { }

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
	private sealed class <SimpleCallCoroutine>d__10 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public Byte[] payload; //Field offset: 0x20
		[Nullable(0)]
		public string fullUrl; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Action<String> errorCallback; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Action<Byte[]> successCallback; //Field offset: 0x38
		[Nullable(0)]
		public string method; //Field offset: 0x40
		[Nullable(0)]
		private UnityWebRequest <www>5__2; //Field offset: 0x48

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
		public <SimpleCallCoroutine>d__10(int <>1__state) { }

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

	private bool _isInitialized; //Field offset: 0x10
	private readonly int _pendingWwwMessages; //Field offset: 0x14

	public override bool IsInitialized
	{
		 get { } //Length: 8
	}

	public PlayFabUnityHttp() { }

	public override bool get_IsInitialized() { }

	public override int GetPendingMessages() { }

	public override void Initialize() { }

	public override void MakeApiCall(object reqContainerObj) { }

	public override void OnDestroy() { }

	public void OnError(string error, CallRequestContainer reqContainer) { }

	public void OnResponse(string response, CallRequestContainer reqContainer) { }

	[IteratorStateMachine(typeof(<Post>d__12))]
	private IEnumerator Post(CallRequestContainer reqContainer) { }

	[IteratorStateMachine(typeof(<SimpleCallCoroutine>d__10))]
	private static IEnumerator SimpleCallCoroutine(string method, string fullUrl, Byte[] payload, Action<Byte[]> successCallback, Action<String> errorCallback) { }

	public override void SimpleGetCall(string fullUrl, Action<Byte[]> successCallback, Action<String> errorCallback) { }

	public override void SimplePostCall(string fullUrl, Byte[] payload, Action<Byte[]> successCallback, Action<String> errorCallback) { }

	public override void SimplePutCall(string fullUrl, Byte[] payload, Action<Byte[]> successCallback, Action<String> errorCallback) { }

	public override void Update() { }

}

