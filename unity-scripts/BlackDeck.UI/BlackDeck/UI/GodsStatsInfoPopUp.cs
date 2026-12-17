using UnityEngine;

namespace BlackDeck.UI;

public class GodsStatsInfoPopUp : InfoPopUp
{
	[SerializeField]
	private GodsStatPanel strengthStatPanel;

	[SerializeField]
	private GodsStatPanel criticalDamageStatPanel;

	[SerializeField]
	private GodsStatPanel criticalChanceStatPanel;

	private IFeatureCardCollection _featureCardCollection;

	private IDeckCard _deckCard;

	public override void OnCreate()
	{
	}

	public void Setup(IDeckCard deckCard, RectTransform rect)
	{
	}

	protected override void ResetWindow()
	{
	}

	private void OnCardDestroyed(string id)
	{
	}
}
