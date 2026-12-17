using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarInfoPopUp : BaseWindowWithData<GuildWarLeagueWindowData>, IGuildWindow
{
	[SerializeField]
	[Space]
	private DownloadImage titleImage;

	[SerializeField]
	private DownloadImage titleRightImage;

	[SerializeField]
	private DownloadImage titleLeftImage;

	[SerializeField]
	private TabsPanel tabsPanel;

	[SerializeField]
	[Space]
	private GuildWarInfoTrophiesPanel trophiesPanel;

	[SerializeField]
	private GuildWarInfoRulesPanel rulesPanel;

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

	private void OnTabSelected(TabInfo tabInfo)
	{
	}
}
