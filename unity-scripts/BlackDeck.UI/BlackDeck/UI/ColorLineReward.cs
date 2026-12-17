using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class ColorLineReward : BaseElement
{
	[SerializeField]
	private RectTransform root;

	private readonly List<OfferItem> _rewards;

	public void Setup(IReadOnlyList<IDataModelItem> rewards, int startIndex, int count)
	{
	}

	public override void ResetElement()
	{
	}
}
