namespace TapjoyUnity.Internal.UnityCompat;

[Nullable(0)]
[NullableContext(1)]
internal class SceneManagerCompat
{
	internal static TapjoyAction<SceneCompat, SceneCompat> activeSceneChanged; //Field offset: 0x0
	internal static TapjoyAction<SceneCompat, Int32> sceneLoaded; //Field offset: 0x8
	internal static TapjoyAction<SceneCompat> sceneUnloaded; //Field offset: 0x10

	internal static int sceneCount
	{
		internal get { } //Length: 104
	}

	public SceneManagerCompat() { }

	internal static int get_sceneCount() { }

	internal static SceneCompat GetActiveScene() { }

	internal static SceneCompat GetSceneAt(int index) { }

}

