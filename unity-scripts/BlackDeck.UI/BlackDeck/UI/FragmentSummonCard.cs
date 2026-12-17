using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class FragmentSummonCard : CardBaseUI
{
	[Header("Fragment Summon Card Components")]
	[SerializeField]
	private PanelCardRarity panelCardRarity;

	[SerializeField]
	private TMP_Text priceText;

	[SerializeField]
	private CanvasGroup lockPanelCanvasGroup;

	[SerializeField]
	private Image priceHideImage;

	[SerializeField]
	private Image completedImage;

	private IConfigCard _cardConfig;

	private IDeckCard _deckCard;

	private IFeatureFragmentSummon _featureFragmentSummon;

	private IFeatureCardCollection _featureCardCollection;

	private readonly string _fragmentShardFormat;

	public string CardId => null;

	public override void ResetElement()
	{
	}

	public void Setup(IConfigCard configCard, bool isLocked)
	{
	}

	public void OnCardTap()
	{
	}

	private void UpdatePrice()
	{
	}

	protected override bool RarityFrameVisible()
	{
		return false;
	}
}
