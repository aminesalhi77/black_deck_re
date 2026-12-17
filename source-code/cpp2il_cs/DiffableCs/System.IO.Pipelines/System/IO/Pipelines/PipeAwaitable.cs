namespace System.IO.Pipelines;

[DebuggerDisplay("CanceledState = {_awaitableState}, IsCompleted = {IsCompleted}")]
[Nullable(0)]
[NullableContext(2)]
internal struct PipeAwaitable
{
	[Flags]
	private enum AwaitableState
	{
		None = 0,
		Completed = 1,
		Running = 2,
		Canceled = 4,
		UseSynchronizationContext = 8,
	}

	private sealed class SchedulingContext
	{
		[CompilerGenerated]
		private SynchronizationContext <SynchronizationContext>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private ExecutionContext <ExecutionContext>k__BackingField; //Field offset: 0x18

		public ExecutionContext ExecutionContext
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public SynchronizationContext SynchronizationContext
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public SchedulingContext() { }

		[CompilerGenerated]
		public ExecutionContext get_ExecutionContext() { }

		[CompilerGenerated]
		public SynchronizationContext get_SynchronizationContext() { }

		[CompilerGenerated]
		public void set_ExecutionContext(ExecutionContext value) { }

		[CompilerGenerated]
		public void set_SynchronizationContext(SynchronizationContext value) { }

	}

	private AwaitableState _awaitableState; //Field offset: 0x0
	private Action<Object> _completion; //Field offset: 0x8
	private object _completionState; //Field offset: 0x10
	private SchedulingContext _schedulingContext; //Field offset: 0x18
	private CancellationTokenRegistration _cancellationTokenRegistration; //Field offset: 0x20
	private CancellationToken _cancellationToken; //Field offset: 0x38

	private CancellationToken CancellationToken
	{
		private get { } //Length: 8
	}

	public bool IsCompleted
	{
		 get { } //Length: 20
	}

	public PipeAwaitable(bool completed, bool useSynchronizationContext) { }

	public void BeginOperation(CancellationToken cancellationToken, Action<Object> callback, object state) { }

	public void Cancel(out CompletionData completionData) { }

	public void CancellationTokenFired(out CompletionData completionData) { }

	public void Complete(out CompletionData completionData) { }

	private void ExtractCompletion(out CompletionData completionData) { }

	private CancellationToken get_CancellationToken() { }

	public bool get_IsCompleted() { }

	public bool ObserveCancellation() { }

	public void OnCompleted(Action<Object> continuation, object state, ValueTaskSourceOnCompletedFlags flags, out CompletionData completionData, out bool doubleCompletion) { }

	public CancellationTokenRegistration ReleaseCancellationTokenRegistration(out CancellationToken cancellationToken) { }

	public void SetUncompleted() { }

}

