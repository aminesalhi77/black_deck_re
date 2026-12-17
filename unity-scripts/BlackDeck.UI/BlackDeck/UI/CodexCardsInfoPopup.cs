using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class CodexCardsInfoPopup : CardInfoPopUp
{
	[Header("Components")]
	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	private TMP_Text titleNewCardsCountText;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public void Setup(IDeckCard deckCard, List<IDeckCard> cards)
	{
	}
}
