namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class LocalTrophyRoadConfigProvider : ITrophyRoadConfigProvider
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IConfigLiveOpsEvent, Boolean> <>9__5_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <GetAllTrophyRoadConfigs>b__5_0(IConfigLiveOpsEvent x) { }

	}

	[CompilerGenerated]
	private struct <GetTrophyRoadConfigAsync>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<IConfigTrophyRoad> <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private AsyncOperationHandle<IConfigTrophyRoad> <op>5__2; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string LocalTrophyRoadTextConfig = "LocalTrophyRoadTextConfig"; //Field offset: 0x0
	private IConfig _config; //Field offset: 0x10
	private ILocalization _localization; //Field offset: 0x18
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0x20

	public LocalTrophyRoadConfigProvider(IConfig config, ILocalization localization) { }

	public override List<IConfigLiveOpsEvent> GetAllTrophyRoadConfigs() { }

	public override IConfigLiveOpsEvent GetEventConfig(string trophyRoadId) { }

	public override int GetRank(IDataPlayer playerData) { }

	[AsyncStateMachine(typeof(<GetTrophyRoadConfigAsync>d__6))]
	public override UniTask<IConfigTrophyRoad> GetTrophyRoadConfigAsync(string trophyRoadId) { }

	public string Localize(string localizationKey) { }

	public string Localize(string localizationKey, Object[] args) { }

}

