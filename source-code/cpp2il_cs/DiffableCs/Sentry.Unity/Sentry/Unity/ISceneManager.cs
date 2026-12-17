namespace Sentry.Unity;

[NullableContext(1)]
internal interface ISceneManager
{

	public event Action<SceneAdapter, SceneAdapter> ActiveSceneChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<SceneAdapter, LoadSceneMode> SceneLoaded
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<SceneAdapter> SceneUnloaded
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_ActiveSceneChanged(Action<SceneAdapter, SceneAdapter> value) { }

	[CompilerGenerated]
	public void add_SceneLoaded(Action<SceneAdapter, LoadSceneMode> value) { }

	[CompilerGenerated]
	public void add_SceneUnloaded(Action<SceneAdapter> value) { }

	[CompilerGenerated]
	public void remove_ActiveSceneChanged(Action<SceneAdapter, SceneAdapter> value) { }

	[CompilerGenerated]
	public void remove_SceneLoaded(Action<SceneAdapter, LoadSceneMode> value) { }

	[CompilerGenerated]
	public void remove_SceneUnloaded(Action<SceneAdapter> value) { }

}

