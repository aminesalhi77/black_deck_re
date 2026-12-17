using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class EffectScroll : ScrollRect
{
	[SerializeField]
	private CanvasGroup arrowBegin;

	[SerializeField]
	private CanvasGroup arrowEnd;

	[SerializeField]
	private float effectDelta;

	public float EffectDelta => 0f;

	public bool IsContentScrollable()
	{
		return false;
	}

	public void SetEnableScroll(bool isEnableScroll, bool isCentred = true)
	{
	}

	public void ResetScroll()
	{
	}

	protected override void LateUpdate()
	{
	}

	private void Calc(float size, float normalizedPosition, int index)
	{
	}

	protected override void OnDisable()
	{
	}
}
