namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class InfoElement : MonoBehaviour
{
	[SerializeField]
	private string infoKeyString; //Field offset: 0x20
	[SerializeField]
	private RectTransform rectTransform; //Field offset: 0x28
	protected string InfoLabel; //Field offset: 0x30
	protected string InfoText; //Field offset: 0x38

	public InfoElement() { }

	private void Awake() { }

	protected override string GetInfoText() { }

	public void Setup(string infoText) { }

	public void ShowInfo() { }

}

