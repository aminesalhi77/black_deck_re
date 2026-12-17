namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class MoneyBoxProgressBar : MonoBehaviour
{
	[SerializeField]
	private TMP_Text startValueLabel; //Field offset: 0x20
	[SerializeField]
	private TMP_Text endValueLabel; //Field offset: 0x28
	[SerializeField]
	private TMP_Text currentValueLabel; //Field offset: 0x30
	[SerializeField]
	private Slider progressBar; //Field offset: 0x38
	[SerializeField]
	private RectTransform bubble; //Field offset: 0x40
	[SerializeField]
	private RectTransform bubblePosition; //Field offset: 0x48
	private MoneyBoxProgressData _data; //Field offset: 0x50
	private int _currentValue; //Field offset: 0x58

	public MoneyBoxProgressBar() { }

	public int GetCurrentValue() { }

	public void SetCurrentValue(int value) { }

	public void SetData(MoneyBoxProgressData data) { }

	private void SetFull() { }

}

