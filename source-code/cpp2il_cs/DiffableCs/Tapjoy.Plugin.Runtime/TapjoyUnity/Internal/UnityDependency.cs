namespace TapjoyUnity.Internal;

[Nullable(0)]
[NullableContext(1)]
public static class UnityDependency
{
	public static TapjoyFunc<Int32> sceneCount; //Field offset: 0x0
	public static TapjoyFunc<SceneCompat> GetActiveScene; //Field offset: 0x8
	public static TapjoyFunc<Int32, SceneCompat> GetSceneAt; //Field offset: 0x10
	public static TapjoyFunc<Object, String> ToJson; //Field offset: 0x18

	public static void OnActiveSceneChanged(SceneCompat oldScene, SceneCompat newScene) { }

	public static void OnSceneLoaded(SceneCompat scene, int loadMode) { }

	public static void OnSceneUnloaded(SceneCompat scene) { }

}

