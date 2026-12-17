namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class GuildWarInfoPopUp : BaseWindowWithData<GuildWarLeagueWindowData>, IGuildWindow
{
	[SerializeField]
	[Space]
	private DownloadImage titleImage; //Field offset: 0x120
	[SerializeField]
	private DownloadImage titleRightImage; //Field offset: 0x128
	[SerializeField]
	private DownloadImage titleLeftImage; //Field offset: 0x130
	[SerializeField]
	private TabsPanel tabsPanel; //Field offset: 0x138
	[SerializeField]
	[Space]
	private GuildWarInfoTrophiesPanel trophiesPanel; //Field offset: 0x140
	[SerializeField]
	private GuildWarInfoRulesPanel rulesPanel; //Field offset: 0x148

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildWarInfoPopUp() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	private void OnTabSelected(TabInfo tabInfo) { }

	protected virtual void ResetWindow() { }

}

