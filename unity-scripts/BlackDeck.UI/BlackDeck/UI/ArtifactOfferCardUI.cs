using UnityEngine;

namespace BlackDeck.UI;

public class ArtifactOfferCardUI : BaseElement
{
	[SerializeField]
	private AttackTypeIcon attackTypeIcon;

	[SerializeField]
	private FractionIcon fractionIcon;

	[SerializeField]
	private UnitTypeIcon unitTypeIcon;

	[SerializeField]
	private PanelCardRarity panelCardRarity;

	[SerializeField]
	private CardHpBar cardHpBar;

	[SerializeField]
	[Space]
	private DefaultButton button;

	[SerializeField]
	private DownloadImage cardImage;

	[Space]
	[SerializeField]
	private GameObject cardState;

	[SerializeField]
	private GameObject emptyState;

	private IDeckCard _deckCard;

	public void Setup(ICardBase cardBaseData = null)
	{
	}

	public override void ResetElement()
	{
	}

	public void CardTap()
	{
	}

	private void UpdateDataDeckCard()
	{
	}
}
