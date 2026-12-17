using UnityEngine;

namespace BlackDeck.UI;

public class LeftMenuPanel : BaseMenuPanel
{
	[SerializeField]
	private MoneyBoxWidget moneyBoxWidget;

	private IFeatureMoneyBox _moneyBox;

	private bool _moneyBoxWidgetIsNotNull;

	public override void OnCreate()
	{
	}

	protected override bool IsNeedShow(GameObject go)
	{
		return false;
	}
}
