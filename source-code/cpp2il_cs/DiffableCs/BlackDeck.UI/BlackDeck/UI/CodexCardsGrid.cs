namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CodexCardsGrid : PoolElement
{
	private readonly List<CodexCardUI> _elements; //Field offset: 0x50

	public CodexCardsGrid() { }

	public void AddElement(CodexCardUI element) { }

	public virtual void ResetElement() { }

}

