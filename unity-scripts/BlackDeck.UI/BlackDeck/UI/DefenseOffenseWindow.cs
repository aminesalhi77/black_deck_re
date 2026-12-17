using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class DefenseOffenseWindow : BaseWindowWithData<GuildWarWindowData>, ITopPanelWindow, IGuildWindow
{
	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	private TopPanel topPanel;

	[SerializeField]
	private GameObject warOverPanel;

	[SerializeField]
	private TMP_Text warOverText;

	[SerializeField]
	private Castle defenseCastle;

	[SerializeField]
	private Castle offenseCastle;

	[SerializeField]
	private TwoPageSwapScroll twoPageSwapScroll;

	[SerializeField]
	private GameObject timerState;

	[SerializeField]
	private TimerBarUI timerBar;

	[SerializeField]
	private GuildWarPointsBar pointsBar;

	private readonly List<NetworkGuildWarAction> _inFightActions;

	private const string LocKey = "Windows.Guilds.GuildWar.DefenseOffenseWindow.";

	private IFeatureGuildWar _featureGuildWar;

	private IFeatureGuilds _featureGuilds;

	private IFeatureTimer _featureTimer;

	private IFeatureTutorial _featureTutorial;

	private bool _isSubscriptionTimer;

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

	protected override void AfterClose()
	{
	}

	public void OnWarLogTap()
	{
	}

	public void OnTopWarriorsTap()
	{
	}

	public void OnInfoButtonTap()
	{
	}

	public void OnGuildIconTap(bool isEnemy)
	{
	}

	public void OpenGuildChatOnClick()
	{
	}

	private void TriggerOpen()
	{
	}

	private void UpdateInfo()
	{
	}

	private void OnPageChanged(int pageIndex)
	{
	}

	private void OnTimerUpdated()
	{
	}

	private void SetupCastles(NetworkGuildWarInfo warInfo)
	{
	}

	private void OnGuildWarsChanged()
	{
	}

	private void OnOpenWindow(IBaseWindow baseWindow)
	{
	}

	private void OnAfterCloseWindow(IBaseWindow baseWindow)
	{
	}

	private void UpdateTwoPageSwapScrollActive()
	{
	}

	private void SubscriptionTimer()
	{
	}

	private void UnSubscriptionTimer()
	{
	}
}
