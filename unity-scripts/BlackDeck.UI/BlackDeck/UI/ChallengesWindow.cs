using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class ChallengesWindow : BaseWindow, ITopPanelWindow
{
	[SerializeField]
	private TopPanel topPanel;

	[SerializeField]
	protected TabsPanel tabPanel;

	[SerializeField]
	protected MissionPanelList missionPanelList;

	[SerializeField]
	protected MissionPanel mainMissionPanel;

	[SerializeField]
	private MissionRefreshHelper missionRefreshHelper;

	[Space]
	[SerializeField]
	protected TMP_Text dungeonsLockedText;

	[SerializeField]
	protected TMP_Text arenaLockedText;

	[SerializeField]
	[Space]
	private List<AlertPanel> tabAlerts;

	private IFeatureMissions _featureMissions;

	private IFeatureRank _featureRank;

	private IEnumerable<IDataModelMission> _missionsRaw;

	private bool _resetScroll;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public ITopPanel TopPanel => null;

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	protected override void AfterOpen()
	{
	}

	public override void OnVisible()
	{
	}

	public void OnCloseButton()
	{
	}

	private void HideOtherWindows()
	{
	}

	private void OnMissionsChanged()
	{
	}

	private void OnTabSelected(TabInfo tabInfo)
	{
	}

	public void SelectTab(int tabIndex)
	{
	}

	private void SelectTabWithAlert()
	{
	}

	private void SetupMissions(int tabIndex, bool isAnimation = false, bool resetScroll = false)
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
