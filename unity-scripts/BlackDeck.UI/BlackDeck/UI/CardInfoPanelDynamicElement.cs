namespace BlackDeck.UI;

public class CardInfoPanelDynamicElement : DynamicElement<CardInfoPanel, IDeckCard>
{
	private readonly CardInfoViewMode _viewMode;

	private bool _isShowRewardState;

	public CardInfoPanelDynamicElement(CardInfoViewMode viewMode)
	{
	}

	protected override void OnSetupView(CardInfoPanel view)
	{
	}

	protected override void OnResetView(CardInfoPanel view)
	{
	}

	public void SetShowRewardState(bool isShowRewardState)
	{
	}
}
