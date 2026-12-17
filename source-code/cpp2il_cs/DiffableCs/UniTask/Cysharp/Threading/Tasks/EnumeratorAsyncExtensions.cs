namespace Cysharp.Threading.Tasks;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class EnumeratorAsyncExtensions
{
	[Nullable(0)]
	private sealed class EnumeratorPromise : IUniTaskSource, IValueTaskSource, IPlayerLoopItem, ITaskPoolNode<EnumeratorPromise>
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			[Nullable(0)]
			public static readonly <>c <>9; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			internal int <.cctor>b__4_0() { }

		}

		[CompilerGenerated]
		private sealed class <ConsumeEnumerator>d__19 : IEnumerator<Object>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x10
			[Nullable(0)]
			private object <>2__current; //Field offset: 0x18
			[Nullable(0)]
			public IEnumerator enumerator; //Field offset: 0x20
			[Nullable(0)]
			private CustomYieldInstruction <cyi>5__2; //Field offset: 0x28
			[Nullable(0)]
			private IEnumerator <innerCoroutine>5__3; //Field offset: 0x30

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
			public <ConsumeEnumerator>d__19(int <>1__state) { }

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
		private sealed class <UnwrapWaitAsyncOperation>d__22 : IEnumerator<Object>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x10
			[Nullable(0)]
			private object <>2__current; //Field offset: 0x18
			[Nullable(0)]
			public AsyncOperation asyncOperation; //Field offset: 0x20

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
			public <UnwrapWaitAsyncOperation>d__22(int <>1__state) { }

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
		private sealed class <UnwrapWaitForSeconds>d__21 : IEnumerator<Object>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x10
			[Nullable(0)]
			private object <>2__current; //Field offset: 0x18
			[Nullable(0)]
			public WaitForSeconds waitForSeconds; //Field offset: 0x20
			private float <second>5__2; //Field offset: 0x28
			private float <elapsed>5__3; //Field offset: 0x2C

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
			public <UnwrapWaitForSeconds>d__21(int <>1__state) { }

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

		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private static TaskPool<EnumeratorPromise> pool; //Field offset: 0x0
		private static readonly FieldInfo waitForSeconds_Seconds; //Field offset: 0x10
		private EnumeratorPromise nextNode; //Field offset: 0x10
		private IEnumerator innerEnumerator; //Field offset: 0x18
		private CancellationToken cancellationToken; //Field offset: 0x20
		private int initialFrame; //Field offset: 0x28
		private bool loopRunning; //Field offset: 0x2C
		private bool calledGetResult; //Field offset: 0x2D
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private UniTaskCompletionSourceCore<Object> core; //Field offset: 0x30

		public override EnumeratorPromise NextNode
		{
			 get { } //Length: 8
		}

		private static EnumeratorPromise() { }

		private EnumeratorPromise() { }

		[IteratorStateMachine(typeof(<ConsumeEnumerator>d__19))]
		private static IEnumerator ConsumeEnumerator(IEnumerator enumerator) { }

		public static IUniTaskSource Create(IEnumerator innerEnumerator, PlayerLoopTiming timing, CancellationToken cancellationToken, out short token) { }

		public override EnumeratorPromise get_NextNode() { }

		public override void GetResult(short token) { }

		public override UniTaskStatus GetStatus(short token) { }

		public override bool MoveNext() { }

		public override void OnCompleted(Action<Object> continuation, object state, short token) { }

		private bool TryReturn() { }

		public override UniTaskStatus UnsafeGetStatus() { }

		[IteratorStateMachine(typeof(<UnwrapWaitAsyncOperation>d__22))]
		private static IEnumerator UnwrapWaitAsyncOperation(AsyncOperation asyncOperation) { }

		[IteratorStateMachine(typeof(<UnwrapWaitForSeconds>d__21))]
		private static IEnumerator UnwrapWaitForSeconds(WaitForSeconds waitForSeconds) { }

	}


	[Extension]
	public static Awaiter GetAwaiter(T enumerator) { }

	[Extension]
	public static UniTask ToUniTask(IEnumerator enumerator, PlayerLoopTiming timing = 8, CancellationToken cancellationToken = null) { }

	[Extension]
	public static UniTask WithCancellation(IEnumerator enumerator, CancellationToken cancellationToken) { }

}

