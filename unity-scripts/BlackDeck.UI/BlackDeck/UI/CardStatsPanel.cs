using UnityEngine;

namespace BlackDeck.UI;

public class CardStatsPanel : BaseElement
{
	[SerializeField]
	private StatPanel strengthStatPanel;

	[SerializeField]
	private StatPanel criticalDamageStatPanel;

	[SerializeField]
	private StatPanel criticalChanceStatPanel;

	[SerializeField]
	private string goodFormatString;

	[SerializeField]
	private string badFormatString;

	private IDeckCard _deckCard;

	public void Setup(IDeckCard cardData)
	{
	}

	public void UpdateStats()
	{
	}

	private string AddArtifactsStat(BigNumber totalValue, BigNumber artifactsValue, bool isPercent)
	{
		return null;
	}

	private string AddArtifactsStat(float totalValue, float artifactsValue, bool isPercent)
	{
		return null;
	}
}
