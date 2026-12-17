namespace SRF.Service;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public abstract class SRDependencyServiceBase : SRServiceBase<T>, IAsyncService
{
	[CompilerGenerated]
	private sealed class <LoadDependencies>d__8 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x0
		[Nullable(0)]
		public SRDependencyServiceBase<T> <>4__this; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Type[] <>7__wrap1; //Field offset: 0x0
		private int <>7__wrap2; //Field offset: 0x0
		[Nullable(0)]
		private IAsyncService <a>5__4; //Field offset: 0x0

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
		public <LoadDependencies>d__8(int <>1__state) { }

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

	private bool _isLoaded; //Field offset: 0x0

	protected abstract Type[] Dependencies
	{
		 get { } //Length: 0
	}

	public override bool IsLoaded
	{
		 get { } //Length: 8
	}

	protected SRDependencyServiceBase`1() { }

	protected abstract Type[] get_Dependencies() { }

	public override bool get_IsLoaded() { }

	[IteratorStateMachine(typeof(<LoadDependencies>d__8))]
	private IEnumerator LoadDependencies() { }

	[Conditional("ENABLE_LOGGING")]
	private void Log(string msg, object target) { }

	protected override void OnLoaded() { }

	protected virtual void Start() { }

}

