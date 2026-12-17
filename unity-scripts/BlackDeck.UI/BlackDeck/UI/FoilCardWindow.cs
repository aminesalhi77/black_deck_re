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

public class FoilCardWindow : BaseWindowWithData<FoilWindowData>, ITopPanelWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CUpgradeFoilAsync_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FoilCardWindow _003C_003E4__this;

		public int totalPrice;

		public int nextFoilLevel;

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
	[Space]
	private TopPanel topPanel;

	[Space]
	[SerializeField]
	private DownloadImage cardImage;

	[SerializeField]
	private PanelCardRarity panelCardRarity;

	[SerializeField]
	private GameObject foilPanel;

	[SerializeField]
	private TMP_Text foilLevelText;

	[Space]
	[SerializeField]
	private CardLevelParamPanel levelParamPanel;

	[SerializeField]
	private CardLevelParamPanel strengthParamPanel;

	[SerializeField]
	private CardLevelParamPanel criticalChanceParamPanel;

	[SerializeField]
	private CardLevelParamPanel criticalDamageParamPanel;

	[Space]
	[SerializeField]
	private TMP_Text maxLevelText;

	[Space]
	[SerializeField]
	private SwapStateButton upgradeFoilButton;

	[SerializeField]
	private TMP_Text upgradePriceText;

	[SerializeField]
	[Space]
	private GameObject maxUpgradeButtonState;

	[SerializeField]
	private Toggle maxUpgradeToggle;

	[Space]
	[SerializeField]
	private SwapStateButton resetFoilButton;

	[SerializeField]
	[Header("FX")]
	private UpgradeLabelPanel[] labelEffectPanels;

	[SerializeField]
	private ParticlePlay upgradeParticle;

	[Space]
	[SerializeField]
	private float foilTextBounceDuration;

	private IFeatureFoil _featureFoil;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureTutorial _featureTutorial;

	private IDeckCard _currentCard;

	private IDeckCard _newCard;

	private UniTask _upgradeTask;

	private bool _isMaxLevelUpgrade;

	private Tween _foilLevelTextAnimation;

	private const string UPGRADE_PRICE_FORMAT = "<sprite name={0}> {1}";

	private const string LEVEL_FORMAT = "+{0}";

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

	public void OpenCardFoilInfo()
	{
	}

	public void MaxUpgradeFoilTap()
	{
	}

	public void OpenResetCardFoilPopUp()
	{
	}

	public void UpgradeCardFoilTap()
	{
	}

	public void UpgradeCardFoilPressed()
	{
	}

	private void TriggerOpen()
	{
	}

	private void UpgradeFoil(int totalPrice, int nextFoilLevel)
	{
	}

	[AsyncStateMachine(typeof(_003CUpgradeFoilAsync_003Ed__44))]
	private UniTask UpgradeFoilAsync(int totalPrice, int nextFoilLevel, CancellationToken token)
	{
		return default;
	}

	private void RefreshWindow()
	{
	}

	private void SetupParamPanel(float currentStat, float nextStat, CardLevelParamPanel paramPanel)
	{
	}

	private void UpgradeAnimation()
	{
	}

	private void EventCardFoilResetHandler(IEventBase eventBase)
	{
	}
}
