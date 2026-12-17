using System;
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

namespace BlackDeck.UI;

public class ArtifactUpgradeWindow : BaseWindowWithData<ArtifactUpgradeWindowData>, ITopPanelWindow
{
	[Serializable]
	public class ButtonLevelState
	{
		public GameObject buttonState;

		public int level;
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003COnAutoUpgradeTapAsync_003Ed__103 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ArtifactUpgradeWindow _003C_003E4__this;

		public CancellationToken token;

		private AutoUpgradePopupData _003Cdata_003E5__2;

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
	private RectTransform infoButtonRect;

	[SerializeField]
	private SetPanel setPanel;

	[SerializeField]
	private ArtifactCard artifactCard;

	[SerializeField]
	private TMP_Text artifactNameText;

	[SerializeField]
	private TMP_Text chanceText;

	[SerializeField]
	private TMP_Text priceText;

	[SerializeField]
	private GameObject equippedState;

	[SerializeField]
	private GameObject chanceState;

	[SerializeField]
	private GameObject textNormalState;

	[SerializeField]
	private GameObject textMaxState;

	[SerializeField]
	private GameObject maxState;

	[SerializeField]
	private GameObject arrowState;

	[SerializeField]
	private GameObject progressFillState;

	[SerializeField]
	private RectTransform arrowRectTransform;

	[SerializeField]
	private Slider levelProgress;

	[SerializeField]
	private Slider levelAnimationProgress;

	[SerializeField]
	private ButtonLevelState[] buttonLevelStates;

	[SerializeField]
	private ArtifactUpgradeStats artifactUpgradeStats;

	[SerializeField]
	private GameObject upgradeState;

	[SerializeField]
	private GameObject upgradeProcessState;

	[SerializeField]
	private CoinButton coinButton;

	[SerializeField]
	private CanvasGroup artifactNameCanvasGroup;

	[SerializeField]
	private CanvasGroup upgradingCanvasGroup;

	[SerializeField]
	private CanvasGroup successCanvasGroup;

	[SerializeField]
	private CanvasGroup failedCanvasGroup;

	[SerializeField]
	private Transform successTransform;

	[SerializeField]
	private Transform failedTransform;

	[SerializeField]
	private Transform levelTransform;

	[SerializeField]
	private GameObject progressUpgradeState;

	[SerializeField]
	private GameObject progressFailedState;

	[SerializeField]
	private GameObject upgradeEffectUpgradeState;

	[SerializeField]
	private GameObject upgradeEffectFailedState;

	[SerializeField]
	private GameObject upgradeEffectState;

	[SerializeField]
	private GameObject successEffectState;

	[SerializeField]
	private CanvasGroup successEffectCanvasGroup;

	[SerializeField]
	private CanvasGroup successEffectLightCanvasGroup;

	[SerializeField]
	private Transform successLevelEffectTransform;

	[SerializeField]
	private Transform failedLevelEffectTransform;

	[SerializeField]
	private CanvasGroup successLevelEffectCanvasGroup;

	[SerializeField]
	private CanvasGroup failedLevelEffectCanvasGroup;

	[SerializeField]
	private Transform upgradeEffectTransform;

	[SerializeField]
	private Transform successEffectTransform;

	[SerializeField]
	private CardAttributePanel cardAttributePanel;

	private IFeatureLevelUpEquipment _featureLevelUpEquipment;

	private IFeatureTutorial _featureTutorial;

	private IDataModelEquipment _equipment;

	private IDeckCard? _deckCard;

	private IDataLevelUpEquipmentChanged _levelUpEvent;

	private EUpgradeOption _upgradeOption;

	private Tween _fadeVisibleAnimation;

	private Tween _fadeInvisibleAnimation;

	private Tween _bounceAnimation;

	private Tween _progressAnimation;

	private Tween _upgradeEffectScaleAnimation;

	private Tween _successEffectScaleAnimation;

	private Tween _successEffectFadeAnimation;

	private Tween _successEffectLightAnimation;

	private Tween _levelEffectBounceAnimation;

	private Tween _levelEffectFadeAnimation;

	private Sequence _timerSequence;

	private bool _isAnimationState;

	private bool _isFastAnimation;

	private float _animationFactor;

	private const float BaseAnimationFactor = 1f;

	private const float FastAnimationFactor = 0.5f;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	private float FadeDuration => 0f;

	private float BounceDuration => 0f;

	private float LevelEffectFadeDuration => 0f;

	private float LevelEffectBounceDuration => 0f;

	private float ProgressDuration => 0f;

	private float SuccessEffectDuration => 0f;

	private float SuccessEffectLightDuration => 0f;

	private float SuccessDelayDuration => 0f;

	private float FailedEffectDelayDuration => 0f;

	private float FailedEffectDuration => 0f;

	private float FailedDelayDuration => 0f;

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

	protected override void AfterOpen()
	{
	}

	public override void OnVisible()
	{
	}

	protected override void AfterClose()
	{
	}

	public void OnInfoTap()
	{
	}

	public void OnUpgradeInfoTap(int toLevel)
	{
	}

	public void OnUpgradeTap()
	{
	}

	public void OnStopTap()
	{
	}

	public void OnAutoUpgradeTap()
	{
	}

	[AsyncStateMachine(typeof(_003COnAutoUpgradeTapAsync_003Ed__103))]
	private UniTask OnAutoUpgradeTapAsync(CancellationToken token)
	{
		return default;
	}

	private void UpdateInfo()
	{
	}

	private void SetUpgradeState(bool isUpgradeState)
	{
	}

	private void StartAnimation()
	{
	}

	private void ShowUpgradingAnimation()
	{
	}

	private void ProgressAnimation()
	{
	}

	private void LevelUpEquipment()
	{
	}

	private void OnLevelUpEquipmentChanged(IDataLevelUpEquipmentChanged levelUpEvent)
	{
	}

	private void ShowSuccessAnimation()
	{
	}

	private void SuccessEndAnimation()
	{
	}

	private void ShowFailedAnimation()
	{
	}

	private void FailedEndAnimation()
	{
	}

	private void CheckEnd()
	{
	}

	private void EndAnimation()
	{
	}

	private void RestartAnimation()
	{
	}

	private void HideTitleText()
	{
	}

	private void SetTimer(float duration, Action action)
	{
	}

	private bool IsStopUpgrading()
	{
		return false;
	}

	private void ResetAnimationStates()
	{
	}

	private void ResetAnimation()
	{
	}
}
