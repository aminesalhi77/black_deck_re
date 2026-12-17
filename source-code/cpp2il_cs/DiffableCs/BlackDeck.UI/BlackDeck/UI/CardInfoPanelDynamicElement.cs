namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class CardInfoPanelDynamicElement : DynamicElement<CardInfoPanel, IDeckCard>
{
	private readonly CardInfoViewMode _viewMode; //Field offset: 0x3C
	private bool _isShowRewardState; //Field offset: 0x40

	public CardInfoPanelDynamicElement(CardInfoViewMode viewMode) { }

	protected virtual void OnResetView(CardInfoPanel view) { }

	protected virtual void OnSetupView(CardInfoPanel view) { }

	public void SetShowRewardState(bool isShowRewardState) { }

}

