using UnityEngine;

namespace BlackDeck.UI;

public class ProfilePopUp : BaseWindow
{
	[Header("Controller")]
	[SerializeField]
	private TabsPanel tabsPanel;

	[SerializeField]
	private RectTransform popUpRect;

	[SerializeField]
	private RectTransform tabsRect;

	[SerializeField]
	private RectTransform contentRect;

	[SerializeField]
	private GrowthFundWidget growthFundWidget;

	[SerializeField]
	private AccountTabContent accountTabContent;

	[SerializeField]
	private GrowthFundOfferPanel growthFundOfferPanel;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	protected override void OnOpen()
	{
	}

	protected override void AfterClose()
	{
	}

	protected override void ResetWindow()
	{
	}

	private void OnTabSelected(TabInfo tabInfo)
	{
	}
}
