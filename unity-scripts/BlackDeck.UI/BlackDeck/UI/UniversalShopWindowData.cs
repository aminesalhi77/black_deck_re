using System;

namespace BlackDeck.UI;

public class UniversalShopWindowData : WindowData
{
	public Func<DateTime>? GetRefreshTime { get; }

	public string ShopId { get; }

	public UniversalShopWindowData(string shopId, Func<DateTime>? getRefreshTime = null)
	{
	}
}
