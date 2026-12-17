namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class InfoTransformationCardPanel : BaseElement
{
	[SerializeField]
	private DownloadImage cardImage; //Field offset: 0x30
	private Action _onCardClick; //Field offset: 0x38

	public InfoTransformationCardPanel() { }

	public virtual void ResetElement() { }

	public void Setup(string cardId, Action onCardClick) { }

	public void ShowCardInfo() { }

}

