namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class OfferDynamicElement : DynamicElement<OfferDynamicPanel, OfferDynamic>
{
	private readonly SourceType _source; //Field offset: 0x3C

	public OfferDynamicElement(SourceType source) { }

	protected virtual void OnResetView(OfferDynamicPanel view) { }

	protected virtual void OnSetupView(OfferDynamicPanel view) { }

}

