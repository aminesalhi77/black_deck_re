using UnityEngine;

namespace BlackDeck.UI;

public class TempleRaidingRandomLoot : BaseElement
{
	[SerializeField]
	private LootItem lootItem;

	public bool IsActive => false;

	public void Setup(IDataModelItem item)
	{
	}

	public void TakeLoot()
	{
	}
}
