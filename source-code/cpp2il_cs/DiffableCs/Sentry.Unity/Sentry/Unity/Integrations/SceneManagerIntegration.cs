namespace Sentry.Unity.Integrations;

[Nullable(0)]
[NullableContext(1)]
internal class SceneManagerIntegration : ISdkIntegration
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		[Nullable(0)]
		public IHub hub; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal void <Register>g__OnSceneManagerOnSceneLoaded|0(SceneAdapter scene, LoadSceneMode mode) { }

		internal void <Register>g__SceneManagerOnActiveSceneChanged|2(SceneAdapter fromScene, SceneAdapter toScene) { }

		internal void <Register>g__SceneManagerOnSceneUnloaded|1(SceneAdapter scene) { }

	}

	private readonly ISceneManager _sceneManager; //Field offset: 0x10

	public SceneManagerIntegration() { }

	internal SceneManagerIntegration(ISceneManager sceneManager) { }

	public override void Register(IHub hub, SentryOptions options) { }

}

