using UnityEngine;

namespace BlackDeck.UI;

public class GuildLevelLootItem : GameItem
{
	[SerializeField]
	private GameObject collectedState;

	[SerializeField]
	private GameObject collectedMarkState;

	public void SetCollectedState(bool isCollected)
	{
	}

	public void SetCollectedMarkState(bool isCollected)
	{
	}

	public override void ResetElement()
	{
	}
}
