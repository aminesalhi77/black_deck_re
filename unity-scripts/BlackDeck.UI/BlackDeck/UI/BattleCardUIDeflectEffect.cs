using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

public class BattleCardUIDeflectEffect : BaseElement
{
	[SerializeField]
	private BattleCardUIDeflectEffectType type;

	[SerializeField]
	private CanvasGroup canvasGroup;

	private Tween _tweenMove;

	private Tween _tweenAlpha;

	private readonly Vector3 _defaultAnchoredPosition;

	public BattleCardUIDeflectEffectType Type => BattleCardUIDeflectEffectType.None;

	public void Setup()
	{
	}

	public override void ResetElement()
	{
	}

	private void ResetTween()
	{
	}
}
