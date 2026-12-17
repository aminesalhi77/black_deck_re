using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class CardStarController : PoolElement
{
	[SerializeField]
	[Space]
	private CanvasGroup max;

	[SerializeField]
	[Space]
	private List<Image> starsImage;

	[SerializeField]
	private List<Sprite> starsSprite;

	public void Setup(int rarity, int maxRarity, bool isOffDisableStars = false)
	{
	}

	private void Validate(ref int value)
	{
	}

	public override void ResetElement()
	{
	}
}
