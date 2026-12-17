using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class StarsPanel : BaseElement
{
	[SerializeField]
	private List<Image> stars;

	[SerializeField]
	private Color normalColor;

	[SerializeField]
	private Color ascensionColor;

	public void Setup(int rarity, int ascension = 0)
	{
	}
}
