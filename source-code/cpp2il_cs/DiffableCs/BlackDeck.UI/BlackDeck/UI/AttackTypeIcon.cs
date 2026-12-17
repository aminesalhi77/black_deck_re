namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class AttackTypeIcon : BaseElement
{
	private const string Localization = "Info.CardInfo.Text."; //Field offset: 0x0
	[SerializeField]
	private RectTransform mainRect; //Field offset: 0x30
	[SerializeField]
	[Space]
	private DownloadImage effectIcon; //Field offset: 0x38
	[SerializeField]
	private DownloadImage attackTypeIcon; //Field offset: 0x40
	[SerializeField]
	[Space]
	private bool clickable; //Field offset: 0x48
	private string _infoLabel; //Field offset: 0x50
	private string _infoText; //Field offset: 0x58

	public AttackTypeIcon() { }

	public virtual void ResetElement() { }

	public void Setup(IDeckCard deckCard) { }

	public void Setup(string effectName, string attackTypeName, IReadOnlyList<String> effects) { }

	private void SetupInfo(string attackType, IReadOnlyList<String> elements) { }

	public void ShowInfo() { }

}

