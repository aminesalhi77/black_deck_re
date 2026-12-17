using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

internal class CardUpgradeConfigRaw : CardUpgradeConfig
{
	[SerializeField]
	private List<List<int>> ascensionPricesRaw;

	public override void OnAfterDeserialize()
	{
	}
}
