namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SummonDropRateContent : PoolElement
{
	[SerializeField]
	private CanvasGroup canvasGroup; //Field offset: 0x50
	[SerializeField]
	private GridLayoutGroup gridLayoutGroup; //Field offset: 0x58
	[SerializeField]
	private float verticalPadding; //Field offset: 0x60
	private readonly List<IConfigCard> _cards; //Field offset: 0x68
	private bool _isVisible; //Field offset: 0x70

	public SummonDropRateContent() { }

	public void AddCard(IConfigCard card) { }

	public virtual void ResetElement() { }

	public void SetVisible(bool isVisible) { }

	public void UpdateSize() { }

}

