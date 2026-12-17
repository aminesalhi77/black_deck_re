using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class OfferDeckPanel : BaseElement
{
	[SerializeField]
	private GameObject deckPanel;

	[SerializeField]
	private TMP_Text deckNameText;

	[SerializeField]
	private RectTransform contentRect;

	[SerializeField]
	private List<ArtifactOfferCardUI> cards;

	public void Setup()
	{
	}

	public override void ResetElement()
	{
	}
}
