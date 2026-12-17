using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GodsSummonDropRateItem : BaseElement
{
	[SerializeField]
	private TMP_Text dropRateText;

	[SerializeField]
	private TMP_Text quantityDropRateText;

	public void Setup(float dropRate, IConfigGodsSummonDropType config)
	{
	}
}
