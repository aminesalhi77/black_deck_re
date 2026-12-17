namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CoinButton : SwapStateButton
{
	private const string CoinFormat = "<sprite name=Coin> {0}"; //Field offset: 0x0
	[SerializeField]
	private TMP_Text coinText; //Field offset: 0x138
	[SerializeField]
	private TMP_Text coinDisabledText; //Field offset: 0x140

	public CoinButton() { }

	public void Setup(string priceText) { }

	public void Setup(int coin) { }

}

