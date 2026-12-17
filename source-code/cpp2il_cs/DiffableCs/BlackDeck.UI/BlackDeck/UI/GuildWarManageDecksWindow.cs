namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarManageDecksWindow : BaseWindow, ITopPanelWindow, IGuildWindow
{
	[SerializeField]
	private TopPanel topPanel; //Field offset: 0x118
	[SerializeField]
	private DownloadImage backgroundImage; //Field offset: 0x120
	[SerializeField]
	private List<GuildWarManageDeckPanel> decks; //Field offset: 0x128
	private IFeatureDecks _featureDecks; //Field offset: 0x130
	private IFeatureAutoEquipDeck _featureAutoEquipDeck; //Field offset: 0x138
	private IFeatureTutorial _featureTutorial; //Field offset: 0x140

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildWarManageDecksWindow() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	protected virtual void OnClose() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	public virtual void OnVisible() { }

	protected virtual void ResetWindow() { }

	private void SetupDecks() { }

	private void TriggerOpen() { }

}

