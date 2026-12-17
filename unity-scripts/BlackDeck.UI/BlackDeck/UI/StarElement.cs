using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class StarElement : BaseElement
{
	[SerializeField]
	private CanvasGroup canvasGroup;

	[SerializeField]
	private CanvasGroup normalState;

	[SerializeField]
	private CanvasGroup ascensionState;

	[SerializeField]
	private CanvasGroup evolveAnimationState;

	[SerializeField]
	private CanvasGroup backgroundState;

	[SerializeField]
	private Animation evolveAnimation;

	[SerializeField]
	private Animation ascensionAnimation;

	[SerializeField]
	private Image evolveAnimationImage;

	[SerializeField]
	private Image ascensionAnimationImage;

	private IDeckCard _deckCard;

	private int _index;

	public void Setup(IDeckCard deckCard, int index)
	{
	}

	public override void ResetElement()
	{
	}

	public void SetEvolveAnimation()
	{
	}

	public void SetAscensionAnimation()
	{
	}

	public void SetBackground()
	{
	}

	private static void SetColorAlpha(Image image, float alpha)
	{
	}
}
