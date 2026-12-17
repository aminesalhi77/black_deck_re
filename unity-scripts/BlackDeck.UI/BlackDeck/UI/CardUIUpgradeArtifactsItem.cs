using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class CardUIUpgradeArtifactsItem : PoolElement
{
	[SerializeField]
	private StarsPanel starsPanel;

	[SerializeField]
	private TMP_Text levelText;

	[SerializeField]
	[Space]
	private DownloadImage cardIcon;

	[SerializeField]
	private PanelCardRarity panelCardRarity;

	[SerializeField]
	private ArtifactsPictogram artifactsPictogram;

	private ICardLevelProgress _cardLevelProgress;

	private IDeckCard _deckCard;

	public void Setup(IDeckCard deckCard)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnClickHandler()
	{
	}
}
