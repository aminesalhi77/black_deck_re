using System;

namespace BlackDeck.UI;

public class TrophyRoadWindowData : WindowData
{
	public string EventId { get; }

	public IConfigLiveOpsEvent EventConfig { get; }

	public IConfigTrophyRoad TrophyRoadConfig { get; }

	public Action? OnInfoButtonClick { get; }

	public Action? OnShopButtonClick { get; }

	public IConfigLiveOpsEvent ShopEventConfig { get; }

	public TrophyRoadWindowData(IConfigLiveOpsEvent eventConfig, Action? onInfoButtonClick, Action? onShopButtonClick, IConfigLiveOpsEvent shopEventConfig)
	{
	}
}
