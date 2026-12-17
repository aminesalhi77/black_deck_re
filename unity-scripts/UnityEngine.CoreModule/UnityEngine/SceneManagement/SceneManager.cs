using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Events;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine.SceneManagement;

[NativeHeader("Runtime/Export/SceneManager/SceneManager.bindings.h")]
[RequiredByNativeCode]
public class SceneManager
{
	internal static bool s_AllowLoadScene;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static UnityAction<Scene, LoadSceneMode> m_sceneLoaded;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static UnityAction<Scene> m_sceneUnloaded;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private static UnityAction<Scene, Scene> m_activeSceneChanged;

	public static int sceneCount
	{
		[NativeHeader("Runtime/SceneManager/SceneManager.h")]
		[NativeMethod("GetSceneCount")]
		[StaticAccessor("GetSceneManager()", StaticAccessorType.Dot)]
		get
		{
			return 0;
		}
	}

	public static event UnityAction<Scene, LoadSceneMode> sceneLoaded
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event UnityAction<Scene> sceneUnloaded
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event UnityAction<Scene, Scene> activeSceneChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	[StaticAccessor("SceneManagerBindings", StaticAccessorType.DoubleColon)]
	public static Scene GetActiveScene()
	{
		return default;
	}

	[StaticAccessor("SceneManagerBindings", StaticAccessorType.DoubleColon)]
	public static Scene GetSceneByName(string name)
	{
		return default;
	}

	[NativeThrows]
	[StaticAccessor("SceneManagerBindings", StaticAccessorType.DoubleColon)]
	public static Scene GetSceneAt(int index)
	{
		return default;
	}

	[NativeThrows]
	[StaticAccessor("SceneManagerBindings", StaticAccessorType.DoubleColon)]
	private static AsyncOperation UnloadSceneAsyncInternal(Scene scene, UnloadSceneOptions options)
	{
		return null;
	}

	private static AsyncOperation LoadSceneAsyncNameIndexInternal(string sceneName, int sceneBuildIndex, LoadSceneParameters parameters, bool mustCompleteNextFrame)
	{
		return null;
	}

	private static AsyncOperation UnloadSceneNameIndexInternal(string sceneName, int sceneBuildIndex, bool immediately, UnloadSceneOptions options, out bool outSuccess)
	{
		outSuccess = default;
		return null;
	}

	[RequiredByNativeCode]
	internal static AsyncOperation LoadFirstScene_Internal(bool async)
	{
		return null;
	}

	public static void LoadScene(string sceneName, [DefaultValue("LoadSceneMode.Single")] LoadSceneMode mode)
	{
	}

	public static Scene LoadScene(string sceneName, LoadSceneParameters parameters)
	{
		return default;
	}

	[ExcludeFromDocs]
	public static void LoadScene(int sceneBuildIndex)
	{
	}

	public static Scene LoadScene(int sceneBuildIndex, LoadSceneParameters parameters)
	{
		return default;
	}

	public static AsyncOperation LoadSceneAsync(string sceneName, [DefaultValue("LoadSceneMode.Single")] LoadSceneMode mode)
	{
		return null;
	}

	[ExcludeFromDocs]
	public static AsyncOperation LoadSceneAsync(string sceneName)
	{
		return null;
	}

	public static AsyncOperation LoadSceneAsync(string sceneName, LoadSceneParameters parameters)
	{
		return null;
	}

	public static AsyncOperation UnloadSceneAsync(string sceneName)
	{
		return null;
	}

	public static AsyncOperation UnloadSceneAsync(Scene scene, UnloadSceneOptions options)
	{
		return null;
	}

	[RequiredByNativeCode]
	private static void Internal_SceneLoaded(Scene scene, LoadSceneMode mode)
	{
	}

	[RequiredByNativeCode]
	private static void Internal_SceneUnloaded(Scene scene)
	{
	}

	[RequiredByNativeCode]
	private static void Internal_ActiveSceneChanged(Scene previousActiveScene, Scene newActiveScene)
	{
	}

	private static void GetActiveScene_Injected(out Scene ret)
	{
		ret = default;
	}

	private static void GetSceneByName_Injected(string name, out Scene ret)
	{
		ret = default;
	}

	private static void GetSceneAt_Injected(int index, out Scene ret)
	{
		ret = default;
	}

	private static AsyncOperation UnloadSceneAsyncInternal_Injected(ref Scene scene, UnloadSceneOptions options)
	{
		return null;
	}
}
