using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class NotEnoughWindows : AnimationTopBarBaseWindow<NotEnoughWindowData>
{
	public enum NotEnoughWindowType
	{
		None = 0,
		Stamina = 1,
		ArenaStamina = 2,
		TowerStamina = 3
	}

	private delegate TimeSpan TimeSpanMessage();

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CPurchase_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int cost;

		public CancellationToken token;

		private UniTask<DataPurchaseTowerStaminaRequest>.Awaiter _003C_003Eu__1;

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

	private const string Localization = "Windows.NotEnough.";

	[Space]
	[SerializeField]
	private TextMeshProUGUI labelText;

	[SerializeField]
	private TextMeshProUGUI bodyText;

	[SerializeField]
	private TextMeshProUGUI barText;

	[SerializeField]
	[Space]
	private TimerBarUI timer;

	[Space]
	[SerializeField]
	private DownloadImage icon;

	[SerializeField]
	private TMP_Text counterLabel;

	[Space]
	[SerializeField]
	private GameObject blueButton;

	[SerializeField]
	private GameObject blueButtonTextState;

	[SerializeField]
	private GameObject blueButtonAdRewardTextState;

	[SerializeField]
	private TextMeshProUGUI blueButtonText;

	[SerializeField]
	private TextMeshProUGUI blueButtonAdRewardText;

	[SerializeField]
	private GameObject greenButton;

	[SerializeField]
	private TextMeshProUGUI greenButtonText;

	[SerializeField]
	private GameObject offerButton;

	[SerializeField]
	private TextMeshProUGUI offerButtonText;

	[SerializeField]
	private TextMeshProUGUI saleLabel;

	[SerializeField]
	private GameObject adRewardLabel;

	[SerializeField]
	private GameObject adSkipTicketLabel;

	private Action _actionBlueButton;

	private Action _actionGreenButton;

	private TimeSpanMessage _timeSpanMessage;

	private TimeSpan _time;

	private int _cost;

	private int _resourceNeeded;

	private int _notEnoughResource;

	private ConfigEnums.ResourceType _resourceType;

	private NotEnoughWindowType _notEnoughWindowType;

	private IFeatureTimer _featureTimer;

	private IFeatureAdRewards _featureAdRewards;

	private IFeatureApplication _featureApplication;

	private IFeatureSubscribe _featureSubscribe;

	private IFeatureShopPacks _featureShopPacks;

	private IFeatureArena _featureArena;

	private DataFeatureResources _dataFeatureResources;

	private Vector3 _blueButtonPosition;

	private Vector3 _greenButtonPosition;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	private void UpdateWindow()
	{
	}

	private void Setup(NotEnoughWindowType notEnoughWindowType, int resourceNeeded)
	{
	}

	private void SetupStamina()
	{
	}

	private void SetupArenaStamina()
	{
	}

	private void SetupTowerStamina()
	{
	}

	private void SetupText(string cost)
	{
	}

	[AsyncStateMachine(typeof(_003CPurchase_003Ed__50))]
	private static UniTask Purchase(int cost, CancellationToken token)
	{
		return default;
	}

	public void OnBlueButtonClick()
	{
	}

	public void OnGreenButtonClick()
	{
	}

	public void OnOfferButtonClick()
	{
	}

	private void SetBlueButtonAdRewardTextState(bool isState)
	{
	}

	private void UpdateAdRewardIcon()
	{
	}

	private void OnAdRewardsNotEnoughShowed(int refillAmount)
	{
	}

	private void ByStaminaPack(string packId)
	{
	}

	private void SetOfferButton()
	{
	}

	private int GetShopPackLootAmount(string packId)
	{
		return 0;
	}
}
