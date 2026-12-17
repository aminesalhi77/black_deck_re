using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class AltarCardState : BaseElement
{
	[SerializeField]
	private RectTransform animationCardRoot;

	[SerializeField]
	private TMP_Text healthText;

	private IDeckCard _deckCard;

	private string _image;

	private (IPoolElement? target, IPoolElement? fallback) _altarAnimationCard;

	public void Setup(IDeckCard deckCard)
	{
	}

	public void UpdateHp(IDeckCard deckCard)
	{
	}

	public void Setup(string image)
	{
	}

	public override void ResetElement()
	{
	}
}
