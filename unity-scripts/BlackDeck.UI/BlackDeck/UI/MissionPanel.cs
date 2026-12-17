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

public class MissionPanel : ScaleElement
{
	private enum ButtonType
	{
		Go = 0,
		Claim = 1,
		Locked = 2,
		Complete = 3
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CCheatCompleteProcess_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public MissionPanel _003C_003E4__this;

		public CancellationToken token;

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
	private struct _003CClaimProcess_003Ed__61 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MissionPanel _003C_003E4__this;

		public CancellationToken token;

		public bool isRewardFromAd;

		public int coinsFactor;

		private UniTask<IReadOnlyList<IDataModelItem>>.Awaiter _003C_003Eu__1;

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
	protected GameObject activeBorder;

	[SerializeField]
	protected GameObject iconPanel;

	[SerializeField]
	protected DownloadImage iconImage;

	[SerializeField]
	protected Image iconBackImage;

	[SerializeField]
	protected Image iconBackGoldImage;

	[SerializeField]
	protected TMP_Text descriptionLabel;

	[Space]
	[SerializeField]
	protected GameObject tierPanel;

	[SerializeField]
	protected TMP_Text tierText;

	[Space]
	[SerializeField]
	protected Image nextArrow;

	[SerializeField]
	protected Image nextArrowActive;

	[Space]
	[SerializeField]
	private MissionTimerUI timer;

	[Space]
	[SerializeField]
	private GameObject partPanel;

	[SerializeField]
	private TMP_Text partText;

	[Space]
	[SerializeField]
	protected RectTransform rewardContainer;

	[SerializeField]
	[Space]
	protected Slider progressSlider;

	[SerializeField]
	protected TMP_Text progressLabel;

	[Space]
	[SerializeField]
	protected GameObject lockedState;

	[SerializeField]
	protected GameObject lockedByRankState;

	[SerializeField]
	protected GameObject completeState;

	[SerializeField]
	protected GameObject goState;

	[SerializeField]
	protected GameObject claimState;

	[SerializeField]
	protected GameObject claimWithAdsState;

	[SerializeField]
	protected RectTransform claimWithAdsBtn;

	[SerializeField]
	protected GameObject cheatCompleteButton;

	[SerializeField]
	protected GameObject adRewardLabel;

	[SerializeField]
	protected GameObject adSkipTicketLabel;

	[Space]
	[SerializeField]
	protected LayoutGroup contentPanel;

	[SerializeField]
	protected LayoutElement contentLayout;

	[Space]
	[SerializeField]
	protected GameObject fading;

	[SerializeField]
	protected TMP_Text lockByRankText;

	[Space]
	[SerializeField]
	protected float normalHeight;

	[SerializeField]
	protected float noIconHeight;

	[SerializeField]
	protected float noIconNoRewardHeight;

	private IDataModelMission _missionData;

	private int _missionIndex;

	private readonly List<MissionRewardItem> _rewards;

	private float _contentPreferredHeight;

	private bool _isCompleteAndCollectedState;

	private IFeatureBattlePass _featureBattlePass;

	private IFeatureTransitionTooltips _featureTransitionTooltips;

	private IFeatureAdRewards _featureAdRewards;

	private IFeatureMissions _featureMissions;

	private IFeaturePlayer _featurePlayer;

	private IFeatureTutorial _featureTutorial;

	private bool _isShowAd;

	private UniTask _claimReward;

	public IDataModelMission GetMissionData => null;

	public bool IsCompleteAndCollectedState => false;

	public override void OnCreate()
	{
	}

	public void Setup(IDataModelMission missionData, int index = -1, IDataModelMission prevMissionData = null)
	{
	}

	public override void ResetElement()
	{
	}

	public void GoButtonClick()
	{
	}

	public void LockedButtonClick()
	{
	}

	public void ClaimButtonClick()
	{
	}

	public void ClaimWithAdsClick()
	{
	}

	private void OnAdRewardAfterShowed(bool isShowed)
	{
	}

	private void OnAdRewardShowed()
	{
	}

	public void CheatCompleteButtonClick()
	{
	}

	[AsyncStateMachine(typeof(_003CClaimProcess_003Ed__61))]
	private UniTask ClaimProcess(CancellationToken token, bool isRewardFromAd = false, int coinsFactor = 1)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCheatCompleteProcess_003Ed__62))]
	private UniTaskVoid CheatCompleteProcess(CancellationToken token)
	{
		return default;
	}

	private void UpdateButtons()
	{
	}

	private ButtonType CheckLockForMainMission(ButtonType buttonType)
	{
		return ButtonType.Go;
	}

	private int UpdateProgress()
	{
		return 0;
	}

	private void UpdateRewards()
	{
	}

	private void ClearRewards()
	{
	}
}
