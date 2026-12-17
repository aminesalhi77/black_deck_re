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

public sealed class CardSkinInfoPopUp : BaseWindowWithData<CardSkinInfoPopUpData>, ITopPanelWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CUpgradeCardSkinAsync_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CardSkinInfoPopUp _003C_003E4__this;

		public bool isAltUpgrade;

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
	[SerializeField]
	private TopPanel topPanel;

	[Space]
	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	private DownloadImage defaultSkinImage;

	[SerializeField]
	private CardSkinNamePanel namePanel;

	[SerializeField]
	[Space]
	private CardSkinBigItem cardSkinItem;

	[SerializeField]
	[Space]
	private CardSkinParamPanel levelParamPanel;

	[SerializeField]
	private CardSkinParamPanel firstStatParamPanel;

	[SerializeField]
	private CardSkinParamPanel secondStatParamPanel;

	[Space]
	[SerializeField]
	private GameObject actionPanelState;

	[SerializeField]
	private GameObject infoPanelState;

	[SerializeField]
	[Space]
	private CanvasGroup upgradeButtonCanvasGroup;

	[SerializeField]
	private CanvasGroup altUpgradeButtonCanvasGroup;

	[SerializeField]
	private LayoutElement upgradeButtonLayoutElement;

	[SerializeField]
	private LayoutElement altUpgradeButtonLayoutElement;

	[SerializeField]
	[Space]
	private GameObject resetButtonState;

	[SerializeField]
	private GameObject assignButtonState;

	[SerializeField]
	private GameObject maxButtonState;

	[SerializeField]
	[Space]
	private TMP_Text upgradePriceText;

	[SerializeField]
	private TMP_Text altUpgradePriceText;

	[SerializeField]
	private TMP_Text ownedSkinsText;

	[Header("FX")]
	[SerializeField]
	private UpgradeLabelPanel[] labelEffectPanels;

	[SerializeField]
	private ParticlePlay upgradeParticle;

	private ISound _sound;

	private ILocalization _localization;

	private IFeatureCardSkins _featureCardSkins;

	private UniTask _cardSkinTask;

	private UniTask<bool> _upgradeTask;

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

	public override void OnBack()
	{
	}

	public void OnDefaultSkinTap()
	{
	}

	public void OnInfoSkinTap()
	{
	}

	public void UpgradeSkinTap()
	{
	}

	public void UpgradeSkinPressed()
	{
	}

	public void AltUpgradeSkinTap()
	{
	}

	public void AltUpgradeSkinPressed()
	{
	}

	public void ResetSkinTap()
	{
	}

	public void AssignSkinTap()
	{
	}

	[AsyncStateMachine(typeof(_003CUpgradeCardSkinAsync_003Ed__43))]
	private UniTask UpgradeCardSkinAsync(bool isAltUpgrade, CancellationToken token)
	{
		return default;
	}

	private void PlayFx()
	{
	}

	private void PlaySfx()
	{
	}

	private void SetupInfoState()
	{
	}

	private void SetupSkinState()
	{
	}

	private void SetupParamPanels()
	{
	}

	private void SetupLevelParamPanel()
	{
	}

	private void SetupStatParamPanel(CardSkinParamPanel paramPanel, ConfigEnums.AbilityStatsType statType)
	{
	}

	private void SetupInitialSkinStats(IConfigCardSkin cardSkin)
	{
	}

	private void SetupStatValueParamPanel(CardSkinParamPanel paramPanel, ConfigEnums.AbilityStatsType statType, float value)
	{
	}

	private void SetupUpgradeStatValueParamPanel(CardSkinParamPanel paramPanel, ConfigEnums.AbilityStatsType statType, float currentValue, float nextValue)
	{
	}

	private void RefreshInfo()
	{
	}

	private void OnCardSkinChanged()
	{
	}

	private void DisableButtonStates()
	{
	}

	private void SetUpgradeButtonsLayoutState(bool isIgnore)
	{
	}
}
