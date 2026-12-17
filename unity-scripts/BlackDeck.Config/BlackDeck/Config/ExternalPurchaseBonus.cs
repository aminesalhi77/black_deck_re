using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ExternalPurchaseBonus
{
	[SerializeField]
	private string id;

	[SerializeField]
	private DataLootConfig bonus;

	public string Id => null;

	public IDataLootConfig Bonus => null;
}
