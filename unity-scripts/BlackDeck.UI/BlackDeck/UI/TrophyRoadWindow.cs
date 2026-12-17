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

public class TrophyRoadWindow : BaseWindowWithData<TrophyRoadWindowData>, ITopPanelWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CScrollOnOpen_003Ed__74 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public TrophyRoadWindow _003C_003E4__this;

		private Cysharp.Threading.Tasks.YieldAwaitable.Awaiter _003C_003Eu__1;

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
	private struct _003CScrollTo_003Ed__71 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public TrophyRoadWindow _003C_003E4__this;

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

	[Space]
	[SerializeField]
	private TopPanel topPanel;

	[SerializeField]
	private DownloadImage tropyRoadImage;

	[SerializeField]
	private TimerBarUI timerBar;

	[SerializeField]
	private TrophyRoadLevelBar levelProgressBar;

	[SerializeField]
	private TrophyRoadEventBar eventProgressBar;

	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	private TMP_Text subTitleText;

	[SerializeField]
	private TMP_Text infoText;

	[SerializeField]
	private TMP_Text descriptionText;

	[SerializeField]
	[Space]
	private float scrollMoveTime;

	[SerializeField]
	private RectTransform contentRect;

	[SerializeField]
	private RectTransform gridView;

	[SerializeField]
	private ScrollRect scrollRect;

	[SerializeField]
	private TrophyRoadDynamicGrid dynamicGrid;

	[SerializeField]
	private GameObject topArrowState;

	[SerializeField]
	private GameObject bottomArrowState;

	[Space]
	[SerializeField]
	private GameObject specialPanelState;

	[SerializeField]
	private GameItem specialPanelItem;

	[SerializeField]
	private TrophyRoadLevelItem specialPanelLevelItem;

	[Space]
	[SerializeField]
	private DownloadImage bonusRewardImage;

	[SerializeField]
	private GameObject bonusPanelClaimState;

	[SerializeField]
	private GameObject bonusPanelInfoState;

	[SerializeField]
	private GameObject notificationState;

	[SerializeField]
	private TMP_Text notificationText;

	[Space]
	[SerializeField]
	private List<TrophyRoadColorElement> colorElements;

	[SerializeField]
	private List<ParticleSystem> colorParticles;

	[SerializeField]
	private List<ParticleSystem> extraColorParticles;

	[SerializeField]
	private Image backgroundImage;

	[Space]
	[SerializeField]
	private GameObject lightUncompletedState;

	[SerializeField]
	private GameObject lightCompletedState;

	[Space]
	[SerializeField]
	private DefaultButton shopDefaultButton;

	[SerializeField]
	private ShopButton shopButton;

	[SerializeField]
	private DefaultButton infoButton;

	[SerializeField]
	private DownloadImage findButtonImage;

	private readonly List<TrophyRoadDynamicGridController> _dynamicGridControllers;

	private int _specialRewardScrollIndex;

	private int _nextRewardScrollIndex;

	private float _nextRewardYPos;

	private float _nextSpecialRewardYPos;

	private float _prevSpecialRewardYPos;

	private UniTask _claimBonusRewardTask;

	private UniTask _scrollTask;

	private ILocalization _localization;

	private IFeatureTrophyRoad _featureTrophyRoad;

	private IFeatureTimer _featureTimer;

	private IFeatureLiveOps _featureLiveOps;

	private const string titleLocalizationKey = "Windows.Event.{0}.Title";

	private const string subTitleLocalizationKey = "Windows.Event.{0}.SubTitle";

	private const string infoLocalizationKey = "Windows.Event.{0}.Info";

	private const string descriptionLocalizationKey = "Windows.Event.{0}.Description";

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public ITopPanel TopPanel => null;

	public void OnBonusRewardClicked()
	{
	}

	public void OnFindButtonClicked()
	{
	}

	public void OnSpecialPanelClicked()
	{
	}

	public void OnScrollArrowClicked()
	{
	}

	public override void OnCreate()
	{
	}

	public void OnScrollChanged(Vector2 change)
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

	private void OnScoreChanged(string eventId)
	{
	}

	private void OnLiveOpsStatusChanged(string eventId)
	{
	}

	private void SetupEventGraphic(IConfigLiveOpsEvent config)
	{
	}

	private void SetupScrollMissions(IReadOnlyList<IDataModelMission> missions)
	{
	}

	private void SetupScrollSpecialMission(List<IDataModelMission> specialRewardMissions)
	{
	}

	private void SetupSpecialRewardPanel(IDataModelMission rewardMission)
	{
	}

	private void UpdateBonusRewardPanel(int bonusRewardsCount)
	{
	}

	private void SetupScrollNextMission(IDataModelMission nextRewardMission)
	{
	}

	[AsyncStateMachine(typeof(_003CScrollTo_003Ed__71))]
	private UniTask ScrollTo(int scrollIndex, CancellationToken token)
	{
		return default;
	}

	private void UpdateScroll(bool isForced)
	{
	}

	private void SetupScroll()
	{
	}

	[AsyncStateMachine(typeof(_003CScrollOnOpen_003Ed__74))]
	private UniTaskVoid ScrollOnOpen()
	{
		return default;
	}

	private Vector3 CalculateScrollPosition(int scrollIndex)
	{
		return default;
	}

	private void OnTimerUpdated()
	{
	}

	private void SetLightState(float progressValue)
	{
	}

	private void InvokeShopButtonClicked()
	{
	}

	private void InvokeInfoButtonClicked()
	{
	}
}
