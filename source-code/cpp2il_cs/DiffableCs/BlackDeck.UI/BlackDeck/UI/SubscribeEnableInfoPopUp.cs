namespace BlackDeck.UI;

public class SubscribeEnableInfoPopUp : InfoPopUp
{
	[Nullable(1)]
	[SerializeField]
	private TextMeshProUGUI subInfoText; //Field offset: 0x1B8

	public SubscribeEnableInfoPopUp() { }

	protected virtual void OnOpen() { }

	private void SetupDescription() { }

	private void SetupHeader() { }

}

