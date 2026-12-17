namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
[UsedImplicitly]
public class FeatureCollection : IFeatureCollection, IModuleInitialize, IModule, IModuleUpdate, IModuleLateUpdate, IModuleOnApplicationPause2, IModuleOnApplicationResume, IModuleDestroy
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		[Nullable(0)]
		public FeatureCollection <>4__this; //Field offset: 0x0
		[Nullable(0)]
		public UniTaskCompletionSource<T> completionSource; //Field offset: 0x0

		public <>c__DisplayClass15_0`1() { }

		internal void <GetFeatureAsync>g__OnFeatureAdded|0(IFeature addedFeature) { }

	}

	[CompilerGenerated]
	private struct <OnApplicationResume>d__21 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureCollection <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Enumerator<IFeature> <>7__wrap1; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private bool _isInitialized; //Field offset: 0x10
	[CompilerGenerated]
	private Action _onInitialized; //Field offset: 0x18
	[CompilerGenerated]
	private Action<IFeature> _onFeatureAdded; //Field offset: 0x20
	private readonly List<IFeature> _featuresList; //Field offset: 0x28
	private readonly Dictionary<Type, IFeature> _featuresCache; //Field offset: 0x30

	private event Action<IFeature> _onFeatureAdded
	{
		[CompilerGenerated]
		private add { } //Length: 176
		[CompilerGenerated]
		private remove { } //Length: 176
	}

	private event Action _onInitialized
	{
		[CompilerGenerated]
		private add { } //Length: 156
		[CompilerGenerated]
		private remove { } //Length: 156
	}

	public event Action OnInitialized
	{
		 add { } //Length: 64
		 remove { } //Length: 4
	}

	public override IReadOnlyList<IFeature> FeaturesList
	{
		 get { } //Length: 8
	}

	public override int Order
	{
		 get { } //Length: 8
	}

	public FeatureCollection() { }

	[CompilerGenerated]
	private void add__onFeatureAdded(Action<IFeature> value) { }

	[CompilerGenerated]
	private void add__onInitialized(Action value) { }

	public void add_OnInitialized(Action value) { }

	private void AddFeature(IFeature feature) { }

	public override IReadOnlyList<IFeature> get_FeaturesList() { }

	public override int get_Order() { }

	public override T GetFeature() { }

	[NullableContext(0)]
	public UniTask<T> GetFeatureAsync() { }

	public override void OnApplicationPause() { }

	[AsyncStateMachine(typeof(<OnApplicationResume>d__21))]
	public override UniTask OnApplicationResume(CancellationToken token) { }

	public override void OnDestroy() { }

	public override void OnInitialize() { }

	public override void OnLateUpdate() { }

	public override void OnUpdate(float deltaTime) { }

	[CompilerGenerated]
	private void remove__onFeatureAdded(Action<IFeature> value) { }

	[CompilerGenerated]
	private void remove__onInitialized(Action value) { }

	public void remove_OnInitialized(Action value) { }

}

