namespace BlackDeck.UI;

public class CardCurrentWarAlertWindow : BaseWindowWithData<CardAlertWindowData>
{
	private IFeatureCardCollection _featureCardCollection;

	private string _cardId;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void OnCancelButtonClick()
	{
	}

	public void OnUnequipButtonClick()
	{
	}

	private void OnCardDestroyed(string id)
	{
	}
}
