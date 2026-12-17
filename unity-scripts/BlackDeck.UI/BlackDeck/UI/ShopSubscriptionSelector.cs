using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class ShopSubscriptionSelector : BaseElement
{
	[SerializeField]
	private bool isComparative;

	[SerializeField]
	private ShopSubscriptionInfo[] subscriptionsView;

	public void Setup(IReadOnlyList<IConfigSubscription> subscriptionsConfig)
	{
	}

	public override void ResetElement()
	{
	}
}
