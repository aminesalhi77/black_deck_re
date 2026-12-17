namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(1)]
public class StartupTracingIntegration : ISdkIntegration
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<Scope> <>9__13_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <AfterSceneLoad>b__13_0(Scope s) { }

	}

	private static ISpan AfterAssembliesSpan; //Field offset: 0x0
	private static ISpan SplashScreenSpan; //Field offset: 0x8
	private static ISpan FirstSceneLoadSpan; //Field offset: 0x10
	private static bool StartupAlreadyCaptured; //Field offset: 0x18
	private static bool IntegrationRegistered; //Field offset: 0x19
	private static IDiagnosticLogger Logger; //Field offset: 0x20

	public StartupTracingIntegration() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::AfterAssembliesLoaded (2))]
	public static void AfterAssembliesLoaded() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::AfterSceneLoad (0))]
	public static void AfterSceneLoad() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	public static void BeforeSceneLoad() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSplashScreen (3))]
	public static void BeforeSplashScreen() { }

	public override void Register(IHub hub, SentryOptions options) { }

}

