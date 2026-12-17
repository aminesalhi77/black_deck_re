namespace BlackDeck.Time;

[Nullable(0)]
[NullableContext(1)]
internal class ModuleTime : ITime, IModuleInitialize, IModule
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public DateTime timeUtc; //Field offset: 0x10

		public <>c__DisplayClass14_0() { }

		internal bool <UpdateTasks>b__0(ITimeModuleTask x) { }

	}

	[CompilerGenerated]
	private sealed class <GetInitTasks>d__15 : IEnumerable<UniTask>, IEnumerable, IEnumerator<UniTask>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private UniTask <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x28
		[Nullable(0)]
		public ModuleTime <>4__this; //Field offset: 0x30
		private CancellationToken cancellationToken; //Field offset: 0x38
		public CancellationToken <>3__cancellationToken; //Field offset: 0x40
		private UpdateEverySecondContext <context>5__2; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IUpdateEverySecondSubTask[] <>7__wrap2; //Field offset: 0x70
		private int <>7__wrap3; //Field offset: 0x78

		private override UniTask System.Collections.Generic.IEnumerator<Cysharp.Threading.Tasks.UniTask>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 12
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 92
		}

		[DebuggerHidden]
		public <GetInitTasks>d__15(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<UniTask> System.Collections.Generic.IEnumerable<Cysharp.Threading.Tasks.UniTask>.GetEnumerator() { }

		[DebuggerHidden]
		private override UniTask System.Collections.Generic.IEnumerator<Cysharp.Threading.Tasks.UniTask>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private struct <UpdateDataTime>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ModuleTime <>4__this; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UpdateTasks>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public DateTime timeUtc; //Field offset: 0x18
		[Nullable(0)]
		public ModuleTime <>4__this; //Field offset: 0x20
		[Nullable(0)]
		private <>c__DisplayClass14_0 <>8__1; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Enumerator<ITimeModuleTask> <>7__wrap1; //Field offset: 0x38
		private Awaiter <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly List<ITimeModuleTask> _timeModuleTasks; //Field offset: 0x10
	private IFeatureApplication _featureApplication; //Field offset: 0x18

	public override int Order
	{
		 get { } //Length: 8
	}

	public override DateTime TimeLocal
	{
		 get { } //Length: 80
	}

	public override DateTime TimeUtc
	{
		 get { } //Length: 80
	}

	public ModuleTime() { }

	public override void AddTask(ITimeModuleTask timeModuleTask) { }

	public override UniTask ForceUpdate(DateTime time, CancellationToken cancellationToken) { }

	public override int get_Order() { }

	public override DateTime get_TimeLocal() { }

	public override DateTime get_TimeUtc() { }

	[IteratorStateMachine(typeof(<GetInitTasks>d__15))]
	private IEnumerable<UniTask> GetInitTasks(CancellationToken cancellationToken) { }

	public override UniTask InitData(CancellationToken cancellationToken) { }

	public override void OnInitialize() { }

	public override void RemoveTask(ITimeModuleTask timeModuleTask) { }

	[AsyncStateMachine(typeof(<UpdateDataTime>d__13))]
	private UniTask UpdateDataTime(CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<UpdateTasks>d__14))]
	private UniTask UpdateTasks(DateTime timeUtc, CancellationToken cancellationToken) { }

}

