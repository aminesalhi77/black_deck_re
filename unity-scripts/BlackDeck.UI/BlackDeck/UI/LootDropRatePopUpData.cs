using System;
using UnityEngine;

namespace BlackDeck.UI;

public class LootDropRatePopUpData : WindowData
{
	public string ShopPackId { get; }

	public Action OnBuy { get; }

	public Action<RectTransform> OnAd { get; }

	public LootDropRatePopUpData(string shopPackId, Action onBuy, Action<RectTransform> onAd)
	{
	}
}
