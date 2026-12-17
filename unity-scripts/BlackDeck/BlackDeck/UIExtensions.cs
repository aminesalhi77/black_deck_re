using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck;

public static class UIExtensions
{
	private static readonly Vector3[] Corners;

	public static void SetVisible(this CanvasGroup canvasGroup, bool isVisible)
	{
	}

	public static void SetAlfa(this Graphic graphic, float newAlfa)
	{
	}

	public static Tween SetFade(this CanvasGroup canvasGroup, bool isVisible, float duration, Action onComplete = null)
	{
		return null;
	}

	public static void SetLayoutText(this TMP_Text elementText, string text)
	{
	}

	public static void ScrollToTop(this ScrollRect scrollRect)
	{
	}

	public static void ScrollToBottom(this ScrollRect scrollRect)
	{
	}

	public static void ScrollToLeft(this ScrollRect scrollRect)
	{
	}

	public static void ScrollToRight(this ScrollRect scrollRect)
	{
	}

	public static Bounds TransformBoundsTo(this RectTransform source, Transform target)
	{
		return default;
	}

	public static float NormalizeScrollDistance(this ScrollRect scrollRect, int axis, float distance)
	{
		return 0f;
	}

	public static Vector2 GetPosition(this RectTransform target)
	{
		return default;
	}

	public static void ScrollToCenter(this ScrollRect scrollRect, RectTransform target)
	{
	}

	public static void ScrollToCenter(this ScrollRect scrollRect, Vector2 position)
	{
	}

	public static void ScrollShift(this ScrollRect scrollRect, float shift)
	{
	}

	public static Tween ScrollToCenterAnimation(this ScrollRect scrollRect, Vector2 position, float time, Action onComplete = null)
	{
		return null;
	}

	public static Tween ScrollFromBottomToTargetAnimation(this ScrollRect scrollRect, Vector2 targetPosition, float time = 0.5f, Action onComplete = null)
	{
		return null;
	}

	public static bool IsTapObjects(this List<GameObject> targets)
	{
		return false;
	}

	public static bool IsInsideTap(this List<GameObject> targets)
	{
		return false;
	}

	public static void SetAlpha(this Image targets, float value)
	{
	}

	public static void SetPositionInScreen(this RectTransform rect, RectTransform parentButton, float offsetButton = 20f, float offsetScreen = 20f)
	{
	}

	public static Vector3[] GetRelativeCorners(this RectTransform sourceRect, Canvas sourceCanvas, Canvas targetCanvas)
	{
		return null;
	}

	public static void GetWorldCornersIgnoringLocalScale(this RectTransform rectTransform, Vector3[] fourCornersArray)
	{
	}
}
