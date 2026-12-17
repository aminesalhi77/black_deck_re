using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class LiveOpsInfoWindow : BaseWindowWithData<LiveOpsWindowData>, ITopPanelWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CUpdateLeaderboard_003Ed__59 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LiveOpsInfoWindow _003C_003E4__this;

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

	[Header("Header Components")]
	[SerializeField]
	private TopPanel topPanel;

	[SerializeField]
	private TMP_Text labelText;

	[Header("Main Panel Components")]
	[SerializeField]
	private TMP_Text label1Text;

	[SerializeField]
	private TMP_Text label2Text;

	[Space]
	[SerializeField]
	private DownloadImage titleImage;

	[Space]
	[SerializeField]
	private CanvasGroup finishedPanelCanvasGroup;

	[SerializeField]
	private GameObject finishedTextPanel;

	[SerializeField]
	private GameObject playerPanel;

	[SerializeField]
	private TimerBarUI timerBar;

	[SerializeField]
	private LiveOpsProgressPanel liveOpsProgressPanel;

	[SerializeField]
	private LiveOpsLeaderboardPanel liveOpsLeaderboardPanel;

	[SerializeField]
	private LiveOpsRulesPanel liveOpsRulesPanel;

	[Space]
	[SerializeField]
	private CanvasGroup usersCountCanvasGroup;

	[SerializeField]
	private TMP_Text usersCountText;

	[SerializeField]
	[Header("Rules Components")]
	private EffectScroll rulesScroll;

	[SerializeField]
	private RectTransform rulesScrollRect;

	[SerializeField]
	private RectTransform infoPanelRect;

	[SerializeField]
	private TMP_Text headerText;

	[SerializeField]
	private TMP_Text liveOpsPointsCountText;

	[SerializeField]
	private TMP_Text infoText;

	[SerializeField]
	private TMP_Text rulesInfoText;

	[SerializeField]
	private GameObject infoPanel;

	[SerializeField]
	private GameObject lineImage;

	[SerializeField]
	private GameObject leaderboardRewardsState;

	[SerializeField]
	private LiveOpsLeaderboardRewards leaderboardRewards;

	[SerializeField]
	[Header("Buttons")]
	private GameObject openRulesButton;

	[SerializeField]
	private GameObject goTournamentButton;

	[SerializeField]
	private GameObject goEventButton;

	[SerializeField]
	private ShopButton shopTournamentButton;

	[SerializeField]
	private ShopButton shopEventButton;

	private string _id;

	private IFeatureLiveOps _featureLiveOps;

	private IFeatureTimer _featureTimer;

	private IFeatureResources _featureResources;

	private IFeaturePlayer _featurePlayer;

	private IConfigLiveOpsEvent _eventConfig;

	private ConfigEnums.LiveOpsEventType _eventType;

	private LiveOpsStatus _status;

	private string _liveOpsPointsIconId;

	private const string EVENT_POINT_KEY = "<size=140%><sprite name={0}></size> {1}/{2}";

	private const string LocalizeKey = "Windows.Event.";

	private const string TooltipsLocalizeKey = "Windows.TransitionTooltips.EventPoints.Info";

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

	public void GoButtonOnClick()
	{
	}

	public void ShopButtonOnClick()
	{
	}

	public void OpenRulesButtonOnClick()
	{
	}

	private void OpenWindow(string windowPoolTag)
	{
	}

	private void OpenWindow(string windowPoolTag, WindowData windowData)
	{
	}

	private void OnLiveOpsStatusChanged(string id)
	{
	}

	private void UpdateTimer()
	{
	}

	private void OnUpdateInfo()
	{
	}

	private void UpdateInfo(bool isScroll)
	{
	}

	private void UpdateTournamentEventInfo()
	{
	}

	[AsyncStateMachine(typeof(_003CUpdateLeaderboard_003Ed__59))]
	private UniTask UpdateLeaderboard(CancellationToken token)
	{
		return default;
	}

	private void SetupInfoText()
	{
	}

	private void OnPlayerIsBannedChanged()
	{
	}

	private void SetupShopButton(ShopButton shopButton)
	{
	}
}
