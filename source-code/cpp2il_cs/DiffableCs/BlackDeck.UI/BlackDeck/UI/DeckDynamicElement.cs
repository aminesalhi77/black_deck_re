namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class DeckDynamicElement : DynamicElement<DeckPanel, DeckDynamicController>
{

	public DeckDynamicElement() { }

	protected virtual void OnResetView(DeckPanel view) { }

	protected virtual void OnSetupView(DeckPanel view) { }

}

