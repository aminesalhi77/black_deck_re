using UnityEngine;

namespace BlackDeck.UI;

public class CodexCardUI : CardBaseUI
{
	[Space]
	[SerializeField]
	private UnitTypeIcon unitTypeIcon;

	[SerializeField]
	private AttackTypeIcon attackTypeIcon;

	[SerializeField]
	private PanelCardRarity panelCardRarity;

	[SerializeField]
	[Space]
	private GameObject notFoundState;

	[SerializeField]
	private GameObject rewardState;

	[SerializeField]
	private ScaleAnim rewardScaleAnim;

	[SerializeField]
	[Space]
	private FoilCardIcon foilCardIcon;

	[Space]
	[SerializeField]
	private CodexCardSkinInfoPanel cardSkinInfoPanel;

	private IFeatureCodex _featureCodex;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureCardSkins _featureCardSkins;

	private IDeckCard _deckCard;

	private IConfigCard _cardConfig;

	private bool _isSupportCardSkins;

	public override void OnCreate()
	{
	}

	public void Setup(IConfigCard cardConfig)
	{
	}

	private void UpdateState()
	{
	}

	public void OnTap()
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
