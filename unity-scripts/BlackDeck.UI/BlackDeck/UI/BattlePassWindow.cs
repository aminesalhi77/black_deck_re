using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class BattlePassWindow : BaseWindowWithData<BattlePassWindowData>
{
	private enum Tab
	{
		Season = 0,
		Tournament = 1
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CScrollTo_003Ed__76 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public BattlePassWindow _003C_003E4__this;

		public int scrollIndex;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CUpdateLeaderboard_003Ed__65 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattlePassWindow _003C_003E4__this;

		public CancellationToken token;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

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

	[Space]
	[Header("Common")]
	[SerializeField]
	private TabsPanel tabsPanel;

	[SerializeField]
	private GameObject findButtonState;

	[SerializeField]
	private GameObject activeState;

	[SerializeField]
	private GameObject finishedState;

	[SerializeField]
	private Image backgroundImage;

	[SerializeField]
	private DownloadImage seasonImage;

	[SerializeField]
	private TMP_Text seasonNameText;

	[SerializeField]
	private TimerBarUI timerBar;

	[SerializeField]
	private Slider progressSlider;

	[SerializeField]
	private TMP_Text progressText;

	[SerializeField]
	private TMP_Text nextLevelText;

	[Header("Ad button")]
	[SerializeField]
	private AdButtonView adView;

	[SerializeField]
	private GameObject adButton;

	[SerializeField]
	private TMP_Text adText;

	[SerializeField]
	[Space]
	[Header("Season")]
	private RectTransform contentRect;

	[SerializeField]
	private BattlePassDynamicGrid battlePassGrid;

	[SerializeField]
	private int bottomScrollPadding;

	[SerializeField]
	private float scrollMoveTime;

	[SerializeField]
	private ScrollRect scrollRect;

	[SerializeField]
	private RectTransform gridView;

	[SerializeField]
	private GameObject seasonButtonsState;

	[SerializeField]
	private GameObject claimAllButton;

	[SerializeField]
	private GameObject rewardsPanelState;

	[SerializeField]
	private LootItem freeReward;

	[SerializeField]
	private LootItem premiumReward;

	[SerializeField]
	private TMP_Text levelReward;

	[Header("Get Pass buttons")]
	[SerializeField]
	private GameObject getDefaultState;

	[SerializeField]
	private GameObject getPremiumState;

	[SerializeField]
	private DefaultButton getDefaultButton;

	[SerializeField]
	private DefaultButton getPremiumButton;

	[SerializeField]
	private DefaultButton defaultButton;

	[SerializeField]
	private DefaultButton premiumButton;

	[SerializeField]
	[Space]
	[Header("Shadow")]
	private Canvas buttonsCanvas;

	[SerializeField]
	private Canvas shadowCanvas;

	[SerializeField]
	[Header("Tournament")]
	[Space]
	private GameObject leaderboardRewardsState;

	[SerializeField]
	private GameObject leaderboardState;

	[SerializeField]
	private LiveOpsLeaderboardPanel leaderboardPanel;

	[SerializeField]
	private LiveOpsLeaderboardRewards leaderboardRewards;

	private IFeatureMissions _featureMissions;

	private IFeatureBattlePass _featureBattlePass;

	private IFeatureLiveOps _featureLiveOps;

	private IFeatureTimer _featureTimer;

	private IFeatureAdRewards _featureAdRewards;

	private IConfigLiveOpsEvent _seasonConfig;

	private IConfigLiveOpsEvent _tournamentConfig;

	private IDataModelLiveOps _eventData;

	private readonly List<BattlePassDynamicGridController> _dynamicGridControllers;

	private DynamicElement<BattlePassLevelElement, BattlePassDynamicGridController> _rewardPanelElement;

	private UniTask _scrollTask;

	private UniTask<bool> _adsTask;

	private const string adRewardFormat = "+{0} <sprite name=BattlePassExp>";

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	public override void SetOrderCanvases(int order)
	{
	}

	public void OnAdButtonClick()
	{
	}

	public void OnRewardPanelClick()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void OnClose()
	{
	}

	protected override void ResetWindow()
	{
	}

	private void SetupWindow()
	{
	}

	private void SetupProgressBar()
	{
	}

	private void SetupSeasonPanel()
	{
	}

	private void SetupTournamentPanel(bool isRefreshing)
	{
	}

	[AsyncStateMachine(typeof(_003CUpdateLeaderboard_003Ed__65))]
	private UniTask UpdateLeaderboard(CancellationToken token)
	{
		return default;
	}

	private void SetupTournamentRules()
	{
	}

	private void SetupSeasonRewards()
	{
	}

	private void SetupBottomPanel()
	{
	}

	private void OnTimerUpdated()
	{
	}

	private void OnNeedRefresh(IEventBase eventBase)
	{
	}

	private void OnNeedRefresh(string id)
	{
	}

	private void OnSeasonFinished(string id)
	{
	}

	private void Refresh()
	{
	}

	private Tab GetTab()
	{
		return Tab.Season;
	}

	private void SetupScroll()
	{
	}

	[AsyncStateMachine(typeof(_003CScrollTo_003Ed__76))]
	private UniTask ScrollTo(int scrollIndex, CancellationToken token)
	{
		return default;
	}

	private bool IsClaimAllActive()
	{
		return false;
	}

	public void OnClickInfoButton()
	{
	}

	public void OnClickFindButton()
	{
	}

	public void OnClickDefaultPassButton()
	{
	}

	public void OnClickPremiumPassButton()
	{
	}

	public void OnClickClaimAll()
	{
	}

	public void OnScrollChanged(Vector2 change)
	{
	}

	public void OnClickTab(int index)
	{
	}

	private void UpdateRewardPanelState()
	{
	}

	private void OnMissionsChanged()
	{
	}

	private void TransitionShowInfoPopUp()
	{
	}
}
