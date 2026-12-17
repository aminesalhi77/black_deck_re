using UnityEngine;

namespace BlackDeck.UI;

public class TempleRaidingProgressPoint : PoolElement
{
	[SerializeField]
	private LootItem lootItem;

	[SerializeField]
	private GameObject completeState;

	[SerializeField]
	private GameObject activeState;

	public void Setup(TempleRaidingProgressPointData data, bool isPremium = false)
	{
	}

	public virtual void OnButtonClick()
	{
	}
}
