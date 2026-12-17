using System.Collections.Generic;
using BlackDeck.UI;
using UnityEngine;

namespace BlackDeck;

public class LootInfoPopUp : InfoPopUp
{
	[SerializeField]
	private LootItem lootItem;

	[SerializeField]
	private GameObject button;

	public void Setup(IDataModelItem loot, RectTransform rect)
	{
	}

	protected override List<GameObject> GetTapGameObjects()
	{
		return null;
	}
}
