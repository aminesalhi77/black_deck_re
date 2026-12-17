namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardHpBar : BaseElement
{
	[SerializeField]
	private TextMeshProUGUI hpText; //Field offset: 0x30
	private BigNumber _lastValueHp; //Field offset: 0x38

	public TextMeshProUGUI HpText
	{
		 get { } //Length: 8
	}

	public CardHpBar() { }

	public TextMeshProUGUI get_HpText() { }

	public void ResetElement() { }

	public void UpdateHpValue(BigNumber value) { }

}

