using System.Collections.Generic;
using BlackDeck.Analytics;
using UnityEngine;

namespace BlackDeck.UI;

public class SelectorPaymentServicePopUp : BaseWindowWithData<SelectorPaymentServicePopUpData>, IAnalyticsWindow
{
	public enum PaymentService
	{
		None = 0,
		Internal = 1,
		External = 2,
		Cancel = 3
	}

	[SerializeField]
	private LootItem bonusLootItem;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public PaymentService SelectPaymentService { get; private set; }

	public IReadOnlyDictionary<string, object> ScreenShowAnalytics => null;

	protected override void OnOpen()
	{
	}

	public override void Hide(bool animated = true)
	{
	}

	public void OnSelectExternalPaymentService()
	{
	}

	public void OnSelectInternalPaymentService()
	{
	}

	public void Reset()
	{
	}
}
