namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureLoadingTaskConfigsProtoLoad : FeatureLoadingTask
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		[Nullable(0)]
		public NetworkConfigInfo networkConfigInfo; //Field offset: 0x10
		[Nullable(0)]
		public FeatureLoadingTaskConfigsProtoLoad <>4__this; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

		[NullableContext(0)]
		internal UniTask<EntityPack> <LoadConfig>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		[Nullable(0)]
		public FeatureLoadingTaskConfigsProtoLoad <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public NetworkConfigInfo networkInfo; //Field offset: 0x18
		[Nullable(0)]
		public EntityPack entityPack; //Field offset: 0x20

		public <>c__DisplayClass6_0() { }

		internal void <LoadFromServer>b__0() { }

	}

	[CompilerGenerated]
	private struct <Execute>d__3 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x18
		[Nullable(0)]
		public FeatureLoadingTaskConfigsProtoLoad <>4__this; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private NetworkRequestBase2<NetworkResultCdnConfig> <request>5__2; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultCdnConfig>> <>u__1; //Field offset: 0x30
		private Awaiter <>u__2; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LoadConfig>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public ICollection<NetworkConfigInfo> networkConfigInfos; //Field offset: 0x18
		[Nullable(0)]
		public FeatureLoadingTaskConfigsProtoLoad <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		private EntityPack <rootEntityPack>5__2; //Field offset: 0x30
		[Nullable(0)]
		private IUniTaskAsyncEnumerator<WhenEachResult`1<EntityPack>> <>7__wrap2; //Field offset: 0x38
		[Nullable(0)]
		private object <>7__wrap3; //Field offset: 0x40
		private int <>7__wrap4; //Field offset: 0x48
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x50
		private Awaiter <>u__2; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LoadFromCache>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<EntityPack> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureLoadingTaskConfigsProtoLoad <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public NetworkConfigInfo networkInfo; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<EntityPack> <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LoadFromServer>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<EntityPack> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureLoadingTaskConfigsProtoLoad <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public NetworkConfigInfo networkInfo; //Field offset: 0x28
		[Nullable(0)]
		private <>c__DisplayClass6_0 <>8__1; //Field offset: 0x30
		[Nullable(0)]
		private UnityWebRequest <request>5__2; //Field offset: 0x38
		private UnityWebRequestAsyncOperationAwaiter <>u__1; //Field offset: 0x40
		[Nullable(0)]
		private MemoryStream <stream>5__3; //Field offset: 0x50
		private Awaiter <>u__2; //Field offset: 0x58
		private Awaiter <>u__3; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private ConfigCache _configCache; //Field offset: 0x30

	public FeatureLoadingTaskConfigsProtoLoad() { }

	protected virtual bool CanExecute(FeatureLoading loading) { }

	[AsyncStateMachine(typeof(<Execute>d__3))]
	protected virtual UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<LoadConfig>d__4))]
	private UniTask LoadConfig(ICollection<NetworkConfigInfo> networkConfigInfos, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<LoadFromCache>d__5))]
	private UniTask<EntityPack> LoadFromCache(NetworkConfigInfo networkInfo) { }

	[AsyncStateMachine(typeof(<LoadFromServer>d__6))]
	private UniTask<EntityPack> LoadFromServer(NetworkConfigInfo networkInfo) { }

	private void SavePackToCache(EntityPack entityPack, NetworkConfigInfo networkInfo) { }

}

