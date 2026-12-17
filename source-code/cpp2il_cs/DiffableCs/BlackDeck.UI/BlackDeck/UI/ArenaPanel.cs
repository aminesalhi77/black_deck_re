namespace BlackDeck.UI;

internal abstract class ArenaPanel : BaseElement
{

	protected ArenaPanel() { }

	[NullableContext(1)]
	public abstract void OnOpen(ITabInfoPayload payload) { }

	public abstract void OnRefresh() { }

}

