using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class GuildWarVictoryDefeatCard : PoolElement
{
	[SerializeField]
	private DownloadImage cardIcon;

	[SerializeField]
	private Image heroFrameImage;

	[SerializeField]
	private GameObject isKilledState;

	[SerializeField]
	private TMP_Text pointsFromKill;

	private IDeckCard _deckCard;

	public void Setup(IDeckCard deckCard, ICardLevelProgress cardProgress)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnClickHandler()
	{
	}
}
