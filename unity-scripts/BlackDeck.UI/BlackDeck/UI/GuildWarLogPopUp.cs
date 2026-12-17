using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarLogPopUp : BaseWindowWithData<GuildWarWindowData>, IGuildWindow
{
	[SerializeField]
	[Space]
	private TMP_Text titleText;

	[Space]
	[SerializeField]
	private GameObject warOverState;

	[SerializeField]
	private GameObject warInProgressState;

	[SerializeField]
	private TimerBarUI warInProgressTimer;

	[SerializeField]
	[Space]
	private GuildWarPointsBar pointsBar;

	[Space]
	[SerializeField]
	private TabsPanel tabsPanel;

	[SerializeField]
	[Space]
	private GuildWarLogPopUpDynamicGrid offenceGrid;

	[SerializeField]
	private GuildWarLogPopUpDynamicGrid defenceGrid;

	[SerializeField]
	[Space]
	private EffectScroll scrollOffence;

	[SerializeField]
	private EffectScroll scrollDefence;

	[SerializeField]
	[Space]
	private GameObject emptyStateOffence;

	[SerializeField]
	private GameObject emptyStateDefence;

	private readonly List<GuildWarLogPopUpDynamicController> _offenceGridControllers;

	private readonly List<GuildWarLogPopUpDynamicController> _defenceGridControllers;

	private IFeatureGuilds _featureGuilds;

	private IFeatureGuildWar _featureGuildWar;

	private IFeatureTimer _featureTimer;

	private NetworkGuildWarInfo _warInfo;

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

	public void OnLeftGuildIconTap()
	{
	}

	public void OnRightGuildIconTap()
	{
	}

	private void OnTimerUpdated()
	{
	}

	private void PrepareDynamicControllers(List<GuildWarLogPopUpDynamicController> gridControllers, bool isOffence, GuildWarLogPopUpDynamicGrid grid, EffectScroll scroll, GameObject emptyState)
	{
	}

	private void OnTabSelected(TabInfo tabInfo)
	{
	}

	private void OnGuildWarsChanged()
	{
	}

	private void ResetScrolls()
	{
	}

	private void ResetScroll(EffectScroll scroll)
	{
	}
}
