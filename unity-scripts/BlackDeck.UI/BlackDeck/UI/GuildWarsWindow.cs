using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

namespace BlackDeck.UI;

public class GuildWarsWindow : BaseWindow, ITopPanelWindow, IGuildWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CResetWindowAsync_003Ed__76 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public GuildWarsWindow _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[SerializeField]
	private TopPanel topPanel;

	[SerializeField]
	private DownloadImage backgroundMyImage;

	[SerializeField]
	private DownloadImage backgroundEnemyImage;

	[SerializeField]
	private GuildIcon guildIcon;

	[SerializeField]
	private TMP_Text onlineText;

	[SerializeField]
	private GameObject prevWeekState;

	[SerializeField]
	private GameObject enemyBgState;

	[SerializeField]
	private GameObject leagueDefaultIconState;

	[SerializeField]
	private GameObject leagueIconState;

	[SerializeField]
	private GameObject leagueChangedState;

	[SerializeField]
	private GameObject leagueUpState;

	[SerializeField]
	private GameObject leagueDownState;

	[SerializeField]
	private GameObject leagueStayState;

	[SerializeField]
	private GameObject highlightState;

	[SerializeField]
	private GameObject notificationState;

	[SerializeField]
	private Image vignette;

	[SerializeField]
	private DownloadImage leagueIcon;

	[SerializeField]
	private RectTransform myBgTransform;

	[SerializeField]
	private RectTransform enemyBgTransform;

	[SerializeField]
	private RectTransform enemyBgTargetTransform;

	[SerializeField]
	private RectTransform weekTransform;

	[SerializeField]
	private RectTransform notificationTransform;

	[SerializeField]
	private EffectScroll scroll;

	[SerializeField]
	private HorizontalScrollSnap scrollSnap;

	[SerializeField]
	private TabsPanel weekTabsPanel;

	[SerializeField]
	private TabsPanel prevWeekTabsPanel;

	[SerializeField]
	private List<WarTab> weekTabs;

	[SerializeField]
	private List<WarTab> prevWeekTabs;

	[SerializeField]
	private GuildWarNoBattleState noBattleState;

	[SerializeField]
	private GuildWarWeekState weekState;

	[SerializeField]
	private GuildWarBattleState battleState;

	[SerializeField]
	private GuildWarBattleLogState battleLogState;

	[SerializeField]
	private Color vignetteMyColor;

	[SerializeField]
	private Color vignetteCenterColor;

	[SerializeField]
	private Color vignetteEnemyColor;

	private IFeatureGuildWar _featureGuildWar;

	private IFeatureGuilds _featureGuilds;

	private IFeatureTimer _featureTimer;

	private IFeatureTutorial _featureTutorial;

	private IReadOnlyList<GuildWarDay> _week;

	private IReadOnlyList<GuildWarDay> _prevWeek;

	private bool _isPrevWeekState;

	private List<GuildWarBaseState> _states;

	private bool _isEnemyBgState;

	private RectTransform _enemyBgTarget;

	private bool _isPreviousActive;

	private int _currentIndex;

	private DateTime _currentMonday;

	private const float NotificationAnimTime = 0.1f;

	private Tween _notificationAnimation;

	private float _targetNotificationScaleX;

	private const float MaxNotificationScaleX = 1f;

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

	private void Setup()
	{
	}

	public void OpenGuildChatOnClick()
	{
	}

	public void OnGuildTap()
	{
	}

	public void OnWeekTabTap(int index)
	{
	}

	public void OnPreviousWeekTabTap(int index)
	{
	}

	public void OnInfoButtonTap()
	{
	}

	public void OnNextWarDefenseTap()
	{
	}

	public void OnLeaderboardTap()
	{
	}

	private void OnAfterCloseWindow(IBaseWindow baseWindow)
	{
	}

	private void TriggerOpen()
	{
	}

	private void TriggerCurrentWarOpen()
	{
	}

	private void TriggerWarChanged()
	{
	}

	private void RefreshGuild(NetworkGuildInfo guildInfo)
	{
	}

	private void UpdateInfo()
	{
	}

	private void UpdateLeagueInfo()
	{
	}

	[AsyncStateMachine(typeof(_003CResetWindowAsync_003Ed__76))]
	private UniTask ResetWindowAsync(CancellationToken token)
	{
		return default;
	}

	private void UpdateUsersOnline(int onlineAmount)
	{
	}

	private void OnGuildChanged(NetworkGuildInfo guildInfo)
	{
	}

	private void OnGuildWarsChanged()
	{
	}

	private void OnDailyRewardsChanged()
	{
	}

	private void SelectTab(List<WarTab> tabs, int index)
	{
	}

	private void SetActiveState(WarTab warTab)
	{
	}

	private void SetActiveState(GuildWarBaseState activeState, WarTab warTab)
	{
	}

	private void SetEnemyBgState(bool isEnemyBgState, RectTransform target = null, float progress = 0.5f)
	{
	}

	private void Update()
	{
	}

	private void OnScrollChangeStart()
	{
	}

	private void OnScrollChangeEnd(int arg0)
	{
	}
}
