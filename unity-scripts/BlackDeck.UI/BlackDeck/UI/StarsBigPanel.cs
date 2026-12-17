using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class StarsBigPanel : BaseElement
{
	[SerializeField]
	private List<Image> stars;

	[SerializeField]
	private List<Image> ascensionStars;

	public void Setup(int rarity, int ascension)
	{
	}
}
