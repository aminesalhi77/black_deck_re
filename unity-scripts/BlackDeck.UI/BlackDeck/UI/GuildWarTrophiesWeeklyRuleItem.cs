using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class GuildWarTrophiesWeeklyRuleItem : PoolElement
{
	[Space]
	[SerializeField]
	private Image headerBackImage;

	[SerializeField]
	private TMP_Text headerText;

	[Space]
	[SerializeField]
	private Image bodyBackImage;

	[SerializeField]
	private TMP_Text amountText;

	public void Setup(string headerText, string amountText, int index)
	{
	}
}
