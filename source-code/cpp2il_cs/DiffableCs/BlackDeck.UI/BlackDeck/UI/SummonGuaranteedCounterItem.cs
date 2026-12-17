namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SummonGuaranteedCounterItem : PoolElement
{
	[SerializeField]
	private Slider counterSlider; //Field offset: 0x50
	[SerializeField]
	[Space]
	private Image cardsImage; //Field offset: 0x58
	[SerializeField]
	[Space]
	private TMP_Text cardRarityText; //Field offset: 0x60
	[SerializeField]
	private TMP_Text rarityCounterText; //Field offset: 0x68
	[SerializeField]
	[Space]
	private GameObject glowEffect; //Field offset: 0x70
	[SerializeField]
	private TMP_Text eventMultiplierText; //Field offset: 0x78
	private string _summonType; //Field offset: 0x80
	private int _maxCounter; //Field offset: 0x88
	private int _index; //Field offset: 0x8C

	public SummonGuaranteedCounterItem() { }

	public virtual void ResetElement() { }

	public void Setup(string summonType, string colorString, string rarityText, int currentCounter, int maxCounter, int index, float eventMultiplier) { }

	public void ShowInfoOnClick() { }

}

