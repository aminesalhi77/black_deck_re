using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GodsLevelUpWindow : BaseWindowWithData<CardUpgradeWindowData>, ITopPanelWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CLevelUpAsync_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GodsLevelUpWindow _003C_003E4__this;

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

	[SerializeField]
	private TopPanel topPanel;

	[SerializeField]
	private TMP_Text titleLabel;

	[SerializeField]
	private TMP_Text subtitleLabel;

	[SerializeField]
	private GodCard godCard;

	[SerializeField]
	private GodStars godStars;

	[SerializeField]
	private CardLevelParamPanel levelParamPanel;

	[SerializeField]
	private CardLevelParamPanel strengthParamPanel;

	[SerializeField]
	private CardLevelParamPanel healthParamPanel;

	[SerializeField]
	private CardLevelParamPanel altarParamPanel;

	[SerializeField]
	private Transform paramsRoot;

	[SerializeField]
	private GameObject altarBG;

	[SerializeField]
	private GameObject maxLevelLabelState;

	[SerializeField]
	private GameObject buttonNormalState;

	[SerializeField]
	private GameObject buttonMaxState;

	[SerializeField]
	private TMP_Text priceText;

	[SerializeField]
	private TMP_Text rewardLabel;

	[SerializeField]
	private TMP_Text maxLevelLabelText;

	[SerializeField]
	private TMP_Text levelText;

	[SerializeField]
	private ParticlePlay fxGod;

	[SerializeField]
	private ParticlePlay fxAltar;

	[SerializeField]
	private RectTransform upgradeButtonRect;

	[SerializeField]
	private UpgradeLabelPanel[] labelEffectPanels;

	[SerializeField]
	private float levelTextAnimationDuration;

	[SerializeField]
	private float levelTextScaleAnimationDuration;

	private IFeatureGods _featureGods;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureTutorial _featureTutorial;

	private UniTask _levelUpTask;

	private IDeckCard _upgradedCard;

	private IDeckCard _deckCard;

	private int _reward;

	private ConfigEnums.ResourceType _resource;

	private TopBarItem _resourceItem;

	private Tween _godLevelTextAnimation;

	private Tween _godLevelTextScaleAnimation;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public ITopPanel TopPanel => null;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	public override void OnVisible()
	{
	}

	protected override void OnClose()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void OnLevelUpTap()
	{
	}

	public void OnLevelUpPressed()
	{
	}

	private void TriggerOpen()
	{
	}

	private void OnCardChanged(IDeckCard deckCard)
	{
	}

	[AsyncStateMachine(typeof(_003CLevelUpAsync_003Ed__48))]
	private UniTask LevelUpAsync(CancellationToken token)
	{
		return default;
	}

	private void StartAnimation()
	{
	}

	private void ResetAnimation()
	{
	}
}
