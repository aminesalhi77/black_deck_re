using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GodsStatPanel : BaseElement
{
	[SerializeField]
	private TMP_Text statValue;

	[SerializeField]
	private TMP_Text statAltarsValue;

	[SerializeField]
	private TMP_Text statTotalValue;

	[SerializeField]
	private string goodFormatString;

	public void Setup(BigNumber value, BigNumber altarsValue, BigNumber totalValue)
	{
	}
}
