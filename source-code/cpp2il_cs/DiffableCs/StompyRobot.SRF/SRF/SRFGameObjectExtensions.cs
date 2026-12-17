namespace SRF;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class SRFGameObjectExtensions
{

	[Extension]
	public static bool EnableComponentIfExists(GameObject obj, bool enable = true) { }

	[Extension]
	public static T GetComponentOrAdd(GameObject obj) { }

	[Extension]
	public static T GetIComponent(GameObject t) { }

	[Extension]
	public static void RemoveComponentIfExists(GameObject obj) { }

	[Extension]
	public static void RemoveComponentsIfExists(GameObject obj) { }

	private static void SetLayerInternal(Transform t, int layer) { }

	[Extension]
	public static void SetLayerRecursive(GameObject o, int layer) { }

}

