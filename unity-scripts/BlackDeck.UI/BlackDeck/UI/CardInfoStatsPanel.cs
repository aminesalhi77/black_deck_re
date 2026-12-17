using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class CardInfoStatsPanel : BaseElement
{
	[SerializeField]
	private TMP_Text strengthText;

	[SerializeField]
	private TMP_Text strengthFoilText;

	[SerializeField]
	private GameObject strengthTextState;

	[SerializeField]
	private GameObject strengthFoilTextState;

	[SerializeField]
	private TMP_Text powerText;

	[SerializeField]
	private AttackTypeIcon attackTypeIcon;

	[SerializeField]
	private AttackTypeInfoElement attackTypeInfoElement;

	[SerializeField]
	private TMP_Text patternText;

	[SerializeField]
	private DownloadImage patternIcon;

	[SerializeField]
	private InfoElement patternInfo;

	public TMP_Text PowerText => null;

	public TMP_Text StrengthText => null;

	public TMP_Text StrengthFoilText => null;

	public void Setup(IDeckCard deckCard)
	{
	}

	public override void ResetElement()
	{
	}
}
