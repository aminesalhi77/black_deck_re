using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class SafeAreaController : MonoBehaviour
{
	private static List<RectTransform> _orderedSafeAreaList;

	private RectTransform _panel;

	private CanvasScaler _canvasScaler;

	private Rect _lastSafeArea;

	public static RectTransform? TopMostSafeArea => null;

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private bool Initialization()
	{
		return false;
	}

	private void Refresh()
	{
	}

	private Rect GetSafeArea()
	{
		return default;
	}

	private void ApplySafeArea(Rect rect)
	{
	}

	private void ApplySafeAreaAnchor(Rect rect)
	{
	}

	private void ApplySafeAreaScale(Rect rect)
	{
	}
}
