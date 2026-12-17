namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class StatParam : MonoBehaviour
{
	[SerializeField]
	private RectTransform nameRectTransform; //Field offset: 0x20
	[SerializeField]
	private TMP_Text valueText; //Field offset: 0x28
	[SerializeField]
	private string goodValueFormat; //Field offset: 0x30
	[SerializeField]
	private string badValueFormat; //Field offset: 0x38

	public StatParam() { }

	public void Setup(string oldValue, string newValue, bool isGood) { }

}

