namespace BlackDeck.UI;

internal abstract class ArenaPanel : BaseElement
{
	public abstract void OnOpen(ITabInfoPayload payload);

	public abstract void OnRefresh();
}
