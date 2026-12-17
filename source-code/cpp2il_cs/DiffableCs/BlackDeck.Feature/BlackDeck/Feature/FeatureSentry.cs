namespace BlackDeck.Feature;

[Nullable(0)]
[NullableContext(1)]
public sealed class FeatureSentry : FeatureBase, IFeatureSentry, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<ICleanNameProvider, String> <>9__9_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<ICleanNameProvider, String> <>9__10_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<NetworkGuildWarChampion, Boolean> <>9__15_1; //Field offset: 0x18
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, Boolean>, Boolean> <>9__15_2; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <AddClosedScreen>b__10_0(ICleanNameProvider w) { }

		[NullableContext(0)]
		internal string <AddShownScreen>b__9_0(ICleanNameProvider w) { }

		[NullableContext(0)]
		internal bool <InvokeOnLogin>b__15_1(NetworkGuildWarChampion c) { }

		[NullableContext(0)]
		internal bool <InvokeOnLogin>b__15_2(KeyValuePair<String, Boolean> x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<String> openedWindows; //Field offset: 0x10

		public <>c__DisplayClass14_0() { }

		internal void <ConfigureOpenedWindowsContext>b__0(Scope scope) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		[Nullable(0)]
		public Dictionary<TimersType, Int64> timers; //Field offset: 0x10

		public <>c__DisplayClass18_0() { }

		internal void <InvokeOnTimerUpdated>b__0(Scope scope) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		[Nullable(0)]
		public Dictionary<ResourceType, Int32> resources; //Field offset: 0x10

		public <>c__DisplayClass19_0() { }

		internal void <InvokeOnResourceChanged>b__0(Scope scope) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		[Nullable(0)]
		public string dsn; //Field offset: 0x10

		public <>c__DisplayClass21_0() { }

		internal void <InitSdk>b__0(SentryOptions x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		[Nullable(0)]
		public string type; //Field offset: 0x10

		public <>c__DisplayClass8_0() { }

		internal void <AddShownPopup>b__0(Scope scope) { }

	}

	private const string SENTRY_DNS = "https://bb0c8ab88460693d928caa61bda177b2@o4509071602024448.ingest.us.sentry.io/4509072196894720"; //Field offset: 0x0
	private IFeatureTutorial _featureTutorial; //Field offset: 0x10
	private IFeatureGuilds _featureGuild; //Field offset: 0x18
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x20
	private IFeatureTimer _featureTimer; //Field offset: 0x28

	public FeatureSentry() { }

	[CompilerGenerated]
	private void <ConfigGuildContext>b__17_0(Scope scope) { }

	[CompilerGenerated]
	private void <InvokeOnLogin>b__15_0(Scope scope) { }

	public override void AddClosedScreen(IReadOnlyList<ICleanNameProvider> openedWindows) { }

	public override void AddShownPopup(string type) { }

	public override void AddShownScreen(IReadOnlyList<ICleanNameProvider> openedWindows) { }

	private void ConfigGuildContext() { }

	private void ConfigureOpenedWindowsContext(List<String> openedWindows) { }

	public override void Init() { }

	private void InitSdk(string dsn) { }

	private void InvokeOnLogin(IEventBase eventBase) { }

	private void InvokeOnMissionsChanged(IEventBase eventBase) { }

	private void InvokeOnResourceChanged(IEventBase eventBase) { }

	private void InvokeOnTimerUpdated() { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	public override void SendButtonClick(string buttonName) { }

	public override ITransactionTracer StartTrace(string stepName) { }

	private void ToggleSdk(bool enabled) { }

	public override void TrySendError(string message) { }

}

