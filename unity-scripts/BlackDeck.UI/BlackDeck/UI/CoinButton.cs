using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class CoinButton : SwapStateButton
{
	[SerializeField]
	private TMP_Text coinText;

	[SerializeField]
	private TMP_Text coinDisabledText;

	private const string CoinFormat = "<sprite name=Coin> {0}";

	public void Setup(int coin)
	{
	}

	public void Setup(string priceText)
	{
	}
}
