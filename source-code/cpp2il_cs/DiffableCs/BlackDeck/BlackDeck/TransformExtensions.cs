namespace BlackDeck;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class TransformExtensions
{
	private static Vector3[] _cornersRect; //Field offset: 0x0
	private static Rect _screen; //Field offset: 0x8
	private static Vector3[] _corners; //Field offset: 0x18
	private static Vector3 _center; //Field offset: 0x20

	[Extension]
	private static int CountCornersVisibleFrom(RectTransform rectTransform, Camera camera = null) { }

	[Extension]
	public static Transform FindChildByRecursion(Transform parent, string name) { }

	[Extension]
	public static string GetPath(Transform obj) { }

	[Extension]
	[Pure]
	public static Rect GetRealRect(RectTransform rectTransform) { }

	[Extension]
	public static Canvas GetRootCanvas(RectTransform rect) { }

	[Extension]
	[Pure]
	public static bool IsFullyVisible(RectTransform rectTransform, Camera camera = null) { }

	[Extension]
	[Pure]
	public static bool IsVisible(RectTransform rectTransform, Camera camera = null) { }

}

