namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public sealed class CardSkinParamPanel : BaseElement
{
	private const string UpgradeFormat = "{0} <size=110%><sprite name=Arrow></size><color=#54FF00> {1}"; //Field offset: 0x0
	[SerializeField]
	private TMP_Text paramNameText; //Field offset: 0x30
	[SerializeField]
	private TMP_Text valueText; //Field offset: 0x38
	[SerializeField]
	[Space]
	private UpgradeParamEffect paramEffect; //Field offset: 0x40
	private bool _isUpgradeState; //Field offset: 0x48

	public CardSkinParamPanel() { }

	public void PlayAnimation() { }

	public virtual void ResetElement() { }

	public void Setup(string paramName) { }

	public void SetupUpgradeValue(string oldValue, string currentValue) { }

	public void SetupValue(string value) { }

}

