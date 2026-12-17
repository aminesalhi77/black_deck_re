namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class FeaturedCard : CardFakeUI
{
	[SerializeField]
	private ButtonController button; //Field offset: 0xB8
	[SerializeField]
	private TMP_Text label; //Field offset: 0xC0

	public FeaturedCard() { }

	public virtual void ResetElement() { }

	public void Setup(UnityAction onTap, string labelText) { }

}

