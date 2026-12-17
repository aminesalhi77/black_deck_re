namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(1)]
public class SceneManagerTracingAPI : SceneManagerAPI
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		[Nullable(0)]
		public ITransactionTracer transaction; //Field offset: 0x10
		[Nullable(0)]
		public SceneManagerTracingAPI <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public string sceneName; //Field offset: 0x20
		[Nullable(0)]
		public ISpan span; //Field offset: 0x28

		public <>c__DisplayClass4_0() { }

		internal void <LoadSceneAsyncByNameOrIndex>b__0(Scope scope) { }

		[NullableContext(0)]
		internal void <LoadSceneAsyncByNameOrIndex>b__1(AsyncOperation _) { }

	}

	private readonly IDiagnosticLogger _logger; //Field offset: 0x10

	public SceneManagerTracingAPI(IDiagnosticLogger logger) { }

	protected virtual AsyncOperation LoadSceneAsyncByNameOrIndex(string sceneName, int sceneBuildIndex, LoadSceneParameters parameters, bool mustCompleteNextFrame) { }

}

