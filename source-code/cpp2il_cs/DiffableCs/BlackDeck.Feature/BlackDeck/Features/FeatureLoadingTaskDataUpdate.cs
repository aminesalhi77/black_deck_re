namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureLoadingTaskDataUpdate : FeatureLoadingTask
{
	[CompilerGenerated]
	private struct <Execute>d__2 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureLoading loading; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<UpdateProfileRequest> <>u__1; //Field offset: 0x28
		private Awaiter <>u__2; //Field offset: 0x40
		[Nullable(0)]
		private Awaiter<Boolean> <>u__3; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public FeatureLoadingTaskDataUpdate() { }

	protected virtual bool CanExecute(FeatureLoading loading) { }

	[AsyncStateMachine(typeof(<Execute>d__2))]
	protected virtual UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken) { }

}

