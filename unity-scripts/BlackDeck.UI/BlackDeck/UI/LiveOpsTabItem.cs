namespace BlackDeck.UI;

public class LiveOpsTabItem
{
	private readonly IConfigLiveOpsGroup _groupConfig;

	private bool _isActive;

	public string TabId => null;

	public bool IsActive => false;

	public string BackgroundImage => null;

	public int Priority => 0;

	public bool NeedShowSingleButton => false;

	public LiveOpsPanelButton Button { get; }

	public LiveOpsBasePanel Panel { get; }

	public LiveOpsTabItem(IConfigLiveOpsGroup groupConfig, LiveOpsPanelButton panelButton, LiveOpsBasePanel panel)
	{
	}

	public TabsPanel.Tab CreateTab()
	{
		return null;
	}

	public void SetActive(bool state)
	{
	}
}
