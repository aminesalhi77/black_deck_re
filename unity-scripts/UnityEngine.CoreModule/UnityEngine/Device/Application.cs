namespace UnityEngine.Device;

public static class Application
{
	public static bool isEditor => false;

	public static string persistentDataPath => null;

	public static RuntimePlatform platform => RuntimePlatform.OSXEditor;
}
