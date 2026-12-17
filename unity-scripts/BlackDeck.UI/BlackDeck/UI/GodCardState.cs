using UnityEngine;

namespace BlackDeck.UI;

public class GodCardState : BaseElement
{
	[SerializeField]
	private RectTransform animationCardRoot;

	private (SpineAnimationCard? target, AnimationCardFallback? fallback) _godAnimationCard;

	public void Setup(string image)
	{
	}

	public override void ResetElement()
	{
	}
}
