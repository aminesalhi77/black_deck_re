using UnityEngine;

namespace BlackDeck.UI;

public class ArtifactsBlock : BaseElement
{
	[SerializeField]
	private ItemSlotsPanel itemSlotsPanel;

	[SerializeField]
	private CardStatsPanel cardStatsPanel;

	private IDeckCard _deckCard;

	public ItemSlotsPanel ItemSlotsPanel => null;

	public void Setup(IDeckCard deckCard, bool isEmptyTapped)
	{
	}

	public override void ResetElement()
	{
	}

	public void SetSelectSlot(EquipmentSlot slot)
	{
	}

	public void Refresh()
	{
	}

	private void OnItemTap(ItemSlot slot)
	{
	}
}
