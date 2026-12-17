using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class LiveOpsWindow : BaseWindow, ITopPanelWindow
{
	[SerializeField]
	[Space]
	private TopPanel topPanel;

	[SerializeField]
	private DownloadImage backgroundImage;

	[Space]
	[SerializeField]
	private DynamicTabsPanel dynamicTabsPanel;

	[SerializeField]
	private Transform buttonsParent;

	[SerializeField]
	private Transform panelsParent;

	private IAssets _assets;

	private IFeatureLiveOps _featureLiveOps;

	private IFeaturePlayer _featurePlayer;

	private IFeatureResources _featureResources;

	private IConfigLiveOps _configLiveOps;

	private readonly List<LiveOpsTabItem> _liveOpsTabs;

	private readonly List<TabsPanel.Tab> _tabs;

	private const string defaultBackground = "Back_1";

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

	public override void OnVisible()
	{
	}

	private void OnTabSelected(TabInfo tabInfo)
	{
	}

	private void OnLiveOpsStatusChanged(string id)
	{
	}

	private void SetupEvents()
	{
	}

	private void SetupEventsGroup(IConfigLiveOpsGroup group)
	{
	}

	private void SetupTabs()
	{
	}

	private LiveOpsTabItem GetPriorityTab()
	{
		return null;
	}

	private void OnPlayerIsBannedChanged()
	{
	}

	private void SetupBackgroundImage(LiveOpsTabItem tab)
	{
	}

	private void Hide()
	{
	}

	private void UpdateTabItems()
	{
	}
}
