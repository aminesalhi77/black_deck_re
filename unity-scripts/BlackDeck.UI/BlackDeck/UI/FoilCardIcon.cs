using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class FoilCardIcon : BaseElement
{
	[SerializeField]
	private GameObject normalState;

	[SerializeField]
	private GameObject disabledState;

	[Space]
	[SerializeField]
	private TMP_Text levelText;

	private const string LevelFormat = "+{0}";

	public void Setup(IDeckCard deckCard)
	{
	}

	public override void ResetElement()
	{
	}
}
