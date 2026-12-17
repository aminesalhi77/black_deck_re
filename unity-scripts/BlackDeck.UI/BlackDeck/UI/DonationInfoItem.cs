using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class DonationInfoItem : PoolElement
{
	[Space]
	[SerializeField]
	private TMP_Text donationText;

	public override void ResetElement()
	{
	}

	public void Setup(string donationText)
	{
	}
}
