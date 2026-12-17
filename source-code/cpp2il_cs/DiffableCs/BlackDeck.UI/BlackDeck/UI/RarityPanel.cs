namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class RarityPanel : BaseElement
{
	[SerializeField]
	private StarElement[] starElements; //Field offset: 0x30

	public RarityPanel() { }

	public virtual void ResetElement() { }

	public void SetAscensionAnimation() { }

	public void SetBackground() { }

	public void SetEvolveAnimation() { }

	public void Setup(IDeckCard deckCard) { }

}

