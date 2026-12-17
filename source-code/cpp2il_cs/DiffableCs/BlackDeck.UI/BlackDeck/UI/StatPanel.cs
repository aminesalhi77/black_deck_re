namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class StatPanel : MonoBehaviour
{
	[SerializeField]
	private TMP_Text titleText; //Field offset: 0x20
	[SerializeField]
	private TMP_Text valueText; //Field offset: 0x28
	private RectTransform _rectTransform; //Field offset: 0x30
	private string _infoLabel; //Field offset: 0x38
	private string _infoText; //Field offset: 0x40
	private bool _isInfo; //Field offset: 0x48

	public StatPanel() { }

	private void Awake() { }

	public void Setup(string value, string infoText) { }

	public void SetupTitleAndValue(string titleString, string value) { }

	public void ShowInfo() { }

}

