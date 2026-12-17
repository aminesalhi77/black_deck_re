using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildQuestsWindow : BaseWindow, ITopPanelWindow, IGuildWindow
{
	[SerializeField]
	[Space]
	private TopPanel topPanel;

	[SerializeField]
	private DownloadImage backgroundImage;

	[SerializeField]
	private TabsPanel tabsPanel;

	[SerializeField]
	private RectTransform weeklyQuestsTabRect;

	[Space]
	[SerializeField]
	private MissionPanelList missionPanelList;

	[SerializeField]
	private MissionPanel mainMissionPanel;

	[SerializeField]
	private MissionRefreshHelper missionRefreshHelper;

	[SerializeField]
	[Space]
	private GuildIcon guildIcon;

	private IFeatureMissions _featureMissions;

	private IFeatureGuilds _featureGuilds;

	private IEnumerable<IDataModelMission> _missionsRaw;

	private bool _resetScroll;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public ITopPanel TopPanel => null;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void OnGuildTap()
	{
	}

	public void OnWeeklyQuestsTabTap()
	{
	}

	private void OnMissionsChanged()
	{
	}

	private void OnGuildChanged(NetworkGuildInfo guildInfo)
	{
	}

	private void UpdateGuildInfo()
	{
	}

	private void SetupMissions(bool isAnimation = false, bool resetScroll = false)
	{
	}

	private void SetupMissions(List<IDataModelMission> missions)
	{
	}

	private void SetupMission(MissionPanel missionPanel, IDataModelMission mission)
	{
	}

	private List<MissionPanel> GetMissionPanels()
	{
		return null;
	}
}
