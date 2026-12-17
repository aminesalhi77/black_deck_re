using UnityEngine;

namespace BlackDeck.UI;

public class CardFakeUI : CardBaseUI
{
	[Space]
	[SerializeField]
	private PanelCardRarity panelCardRarity;

	[SerializeField]
	[Space]
	private StarsPanel stars;

	[SerializeField]
	[Space]
	private GameObject newLabel;

	private bool _cardRarityNotNull;

	private IFeatureTimer _featureTimer;

	public PanelCardRarity PanelCardRarity => null;

	public StarsPanel Stars => null;

	public override void OnCreate()
	{
	}

	public void Setup(string cardImageID = null)
	{
	}

	public void Setup(IConfigCard config)
	{
	}

	public override void ResetElement()
	{
	}

	protected override bool RarityFrameVisible()
	{
		return false;
	}
}
