namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class GodsCardInfoPanelDynamicElement : DynamicElement<GodsCardInfoPanel, IDeckCard>
{
	private readonly CardInfoViewMode _viewMode; //Field offset: 0x3C
	private int _altarCurrentHealth; //Field offset: 0x40

	public GodsCardInfoPanelDynamicElement(CardInfoViewMode viewMode) { }

	protected virtual void OnResetView(GodsCardInfoPanel view) { }

	protected virtual void OnSetupView(GodsCardInfoPanel view) { }

	public void SetAltarCurrentHealth(int altarCurrentHealth) { }

}

