namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class StarElement : BaseElement
{
	[SerializeField]
	private CanvasGroup canvasGroup; //Field offset: 0x30
	[SerializeField]
	private CanvasGroup normalState; //Field offset: 0x38
	[SerializeField]
	private CanvasGroup ascensionState; //Field offset: 0x40
	[SerializeField]
	private CanvasGroup evolveAnimationState; //Field offset: 0x48
	[SerializeField]
	private CanvasGroup backgroundState; //Field offset: 0x50
	[SerializeField]
	private Animation evolveAnimation; //Field offset: 0x58
	[SerializeField]
	private Animation ascensionAnimation; //Field offset: 0x60
	[SerializeField]
	private Image evolveAnimationImage; //Field offset: 0x68
	[SerializeField]
	private Image ascensionAnimationImage; //Field offset: 0x70
	private IDeckCard _deckCard; //Field offset: 0x78
	private int _index; //Field offset: 0x80

	public StarElement() { }

	public virtual void ResetElement() { }

	public void SetAscensionAnimation() { }

	public void SetBackground() { }

	private static void SetColorAlpha(Image image, float alpha) { }

	public void SetEvolveAnimation() { }

	public void Setup(IDeckCard deckCard, int index) { }

}

