using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class SparringPitSlot : PoolElement
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CUpdateCardLayoutAsync_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public SparringPitSlot _003C_003E4__this;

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
	private GameObject cardSlotAddState;

	[SerializeField]
	private GameObject cardSlotLockState;

	[SerializeField]
	private GameObject cardSlotCardState;

	[Space]
	[SerializeField]
	private GameObject actionButtonEmptyCardState;

	[SerializeField]
	private GameObject actionButtonSelectedCardState;

	[SerializeField]
	[Space]
	private GameObject actionButtonEmptyCardUnlockState;

	[SerializeField]
	private GameObject actionButtonEmptyCardUnlockPrevSlotState;

	[SerializeField]
	private GameObject actionButtonEmptyCardUpgradeState;

	[SerializeField]
	private GameObject actionButtonEmptyCardMaxSlotState;

	[Space]
	[SerializeField]
	private GameObject actionButtonSelectedCardTimerState;

	[SerializeField]
	private GameObject actionButtonSelectedCardLevelUpState;

	[SerializeField]
	private GameObject actionButtonSelectedCardMaxCardState;

	[SerializeField]
	[Space]
	private AdBubbleTimerReduce adBubbleTimerReduce;

	[SerializeField]
	private GameObject adBubbleSpace;

	[SerializeField]
	private LayoutGroup cardLayoutGroup;

	[Space]
	[SerializeField]
	private DownloadImage cardImage;

	[SerializeField]
	private TMP_Text cardProgressText;

	[SerializeField]
	private ExpProgressPanel cardProgressSlider;

	[Space]
	[SerializeField]
	private TMP_Text unlockPriceText;

	[SerializeField]
	private TimerBarUI timerBar;

	[SerializeField]
	[Space]
	private TMP_Text addStateLevelText;

	[SerializeField]
	private TMP_Text addStateSpeedText;

	[SerializeField]
	private TMP_Text cardStateLevelText;

	[SerializeField]
	private TMP_Text cardStateSpeedText;

	[SerializeField]
	private ParticlePlay upgradeEffect;

	private IFeatureSparringPit _featureSparringPit;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureCardLevelUp _featureCardLevelUp;

	private IFeatureAdRewards _featureAdRewards;

	private IFeatureTimer _featureTimer;

	private int _slotIndex;

	private IDeckCard? _deckCard;

	private bool _isActionButtonTimerState;

	private const ConfigEnums.ResourceType ResType = ConfigEnums.ResourceType.Gem;

	private UniTask _upgradeSlot;

	private UniTask _cardLevelUpTask;

	private UniTask _adTimeReduceTask;

	public override void OnCreate()
	{
	}

	public void Setup(int slotIndex)
	{
	}

	public override void ResetElement()
	{
	}

	public void UpdateInfo()
	{
	}

	public void UpdateUnlockPrice()
	{
	}

	public void OnEquipTap()
	{
	}

	public void OnUnEquipTap()
	{
	}

	public void OnAdTimeReduceTap()
	{
	}

	public void OnUnlockTap()
	{
	}

	public void OnUpgradeTap()
	{
	}

	public void OnLevelUpTap()
	{
	}

	private void TimerUpdated()
	{
	}

	private void OnCardLevelUp(IDataEventCardLevelUp eventLevelUp)
	{
	}

	private void UpdateCardLayout()
	{
	}

	[AsyncStateMachine(typeof(_003CUpdateCardLayoutAsync_003Ed__51))]
	private UniTaskVoid UpdateCardLayoutAsync()
	{
		return default;
	}
}
