using JetBrains.Annotations;
using UnityEngine;

namespace BlackDeck;

public static class TransformExtensions
{
	private static Vector3[] _cornersRect;

	private static Rect _screen;

	private static Vector3[] _corners;

	private static Vector3 _center;

	public static Transform FindChildByRecursion(this Transform parent, string name)
	{
		return null;
	}

	public static string GetPath(this Transform obj)
	{
		return null;
	}

	public static Canvas GetRootCanvas(this RectTransform rect)
	{
		return null;
	}

	[Pure]
	public static Rect GetRealRect(this RectTransform rectTransform)
	{
		return default;
	}

	[Pure]
	public static bool IsFullyVisible(this RectTransform rectTransform, Camera camera = null)
	{
		return false;
	}

	[Pure]
	public static bool IsVisible(this RectTransform rectTransform, Camera camera = null)
	{
		return false;
	}

	private static int CountCornersVisibleFrom(this RectTransform rectTransform, Camera camera = null)
	{
		return 0;
	}
}
