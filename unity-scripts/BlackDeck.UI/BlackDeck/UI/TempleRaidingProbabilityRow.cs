using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class TempleRaidingProbabilityRow : BaseElement
{
	[SerializeField]
	private DownloadImage itemIcon;

	[SerializeField]
	private TMP_Text quantityLabel;

	[SerializeField]
	private TMP_Text probabilityLabel;

	public void Setup(IDataLootConfig data, float probability)
	{
	}

	public override void ResetElement()
	{
	}
}
