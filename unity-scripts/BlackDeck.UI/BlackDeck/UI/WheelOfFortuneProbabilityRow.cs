using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class WheelOfFortuneProbabilityRow : BaseElement
{
	[SerializeField]
	private DownloadImage itemIcon;

	[SerializeField]
	private TMP_Text quantityLabel;

	[SerializeField]
	private TMP_Text probabilityLabel;

	public void Setup(IConfigWheelOfFortuneItem data, float probability)
	{
	}

	public override void ResetElement()
	{
	}
}
