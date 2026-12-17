using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class GodStar : BaseElement
{
	[SerializeField]
	private Image blackStarImage;

	[Space]
	[SerializeField]
	private GameObject petalsParent;

	[SerializeField]
	private List<Image> petals;

	private Tween? _promoteEffectTween;

	public int Count => 0;

	public void Setup(bool isHideClosedStars, int petalsCount, bool isShowPromoteEffect)
	{
	}

	public override void ResetElement()
	{
	}

	private void ShowPromoteEffect(Image image)
	{
	}
}
