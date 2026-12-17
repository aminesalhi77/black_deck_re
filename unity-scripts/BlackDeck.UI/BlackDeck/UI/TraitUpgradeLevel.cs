using UnityEngine;

namespace BlackDeck.UI;

public class TraitUpgradeLevel : BaseElement
{
	[SerializeField]
	private GameObject emptyState;

	[SerializeField]
	private GameObject readyState;

	[SerializeField]
	private GameObject normalState;

	public void Setup(bool isEmpty, bool isReady)
	{
	}
}
