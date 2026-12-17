namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public sealed class CardSkinStaticParamPanel : BaseElement
{
	[SerializeField]
	private TMP_Text paramNameText; //Field offset: 0x30
	[SerializeField]
	private TMP_Text valueText; //Field offset: 0x38

	public CardSkinStaticParamPanel() { }

	public virtual void ResetElement() { }

	public void Setup(string paramName, string value) { }

}

