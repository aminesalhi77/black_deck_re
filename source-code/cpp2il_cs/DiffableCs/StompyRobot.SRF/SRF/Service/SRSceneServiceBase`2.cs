namespace SRF.Service;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public abstract class SRSceneServiceBase : SRServiceBase<T>, IAsyncService
{
	[CompilerGenerated]
	private sealed class <LoadCoroutine>d__11 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x0
		[Nullable(0)]
		public SRSceneServiceBase<T, TImpl> <>4__this; //Field offset: 0x0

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
		public <LoadCoroutine>d__11(int <>1__state) { }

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

	private TImpl _rootObject; //Field offset: 0x0

	public override bool IsLoaded
	{
		 get { } //Length: 96
	}

	protected TImpl RootObject
	{
		 get { } //Length: 8
	}

	protected abstract string SceneName
	{
		 get { } //Length: 0
	}

	protected SRSceneServiceBase`2() { }

	public override bool get_IsLoaded() { }

	protected TImpl get_RootObject() { }

	protected abstract string get_SceneName() { }

	[IteratorStateMachine(typeof(<LoadCoroutine>d__11))]
	private IEnumerator LoadCoroutine() { }

	[Conditional("ENABLE_LOGGING")]
	private void Log(string msg, object target) { }

	protected virtual void OnDestroy() { }

	protected override void OnLoaded() { }

	protected virtual void Start() { }

}

