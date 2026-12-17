namespace BlackDeck.UI;

public class GodsCardInfoPanelDynamicElement : DynamicElement<GodsCardInfoPanel, IDeckCard>
{
	private readonly CardInfoViewMode _viewMode;

	private int _altarCurrentHealth;

	public GodsCardInfoPanelDynamicElement(CardInfoViewMode viewMode)
	{
	}

	protected override void OnSetupView(GodsCardInfoPanel view)
	{
	}

	protected override void OnResetView(GodsCardInfoPanel view)
	{
	}

	public void SetAltarCurrentHealth(int altarCurrentHealth)
	{
	}
}
