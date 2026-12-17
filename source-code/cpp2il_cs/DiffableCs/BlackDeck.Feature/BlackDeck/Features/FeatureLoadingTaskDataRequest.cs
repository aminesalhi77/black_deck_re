namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureLoadingTaskDataRequest : FeatureLoadingTask
{
	[CompilerGenerated]
	private struct <Execute>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureLoadingTaskDataRequest <>4__this; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		[Nullable(0)]
		public FeatureLoading loading; //Field offset: 0x28
		private bool <useCompression>5__2; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private IReadOnlyDictionary<String, String> <local>5__3; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Dictionary<String, Boolean> <send>5__4; //Field offset: 0x40
		[Nullable(0)]
		private IGameRandom <random>5__5; //Field offset: 0x48
		[Nullable(0)]
		private IGameTime <time>5__6; //Field offset: 0x50
		private Awaiter <>u__1; //Field offset: 0x58
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultProfileGet>> <>u__2; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	private bool IsCopyToStage
	{
		private get { } //Length: 172
	}

	public FeatureLoadingTaskDataRequest() { }

	protected virtual bool CanExecute(FeatureLoading loading) { }

	[AsyncStateMachine(typeof(<Execute>d__4))]
	protected virtual UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken) { }

	private bool get_IsCopyToStage() { }

}

