namespace System.IO.Pipelines;

[IsReadOnly]
[Nullable(0)]
[NullableContext(2)]
internal struct CompletionData
{
	[CompilerGenerated]
	private readonly Action<Object> <Completion>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly object <CompletionState>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly ExecutionContext <ExecutionContext>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly SynchronizationContext <SynchronizationContext>k__BackingField; //Field offset: 0x18

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	public Action<Object> Completion
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public object CompletionState
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ExecutionContext ExecutionContext
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SynchronizationContext SynchronizationContext
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CompletionData(Action<Object> completion, object completionState, ExecutionContext executionContext, SynchronizationContext synchronizationContext) { }

	[CompilerGenerated]
	public Action<Object> get_Completion() { }

	[CompilerGenerated]
	public object get_CompletionState() { }

	[CompilerGenerated]
	public ExecutionContext get_ExecutionContext() { }

	[CompilerGenerated]
	public SynchronizationContext get_SynchronizationContext() { }

}

