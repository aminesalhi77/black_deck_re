using System.Collections.Generic;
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

public class AutoGrindingSettingWindow : AnimationTopBarBaseWindow<AutoGrindingSettingWindowData>
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003COnContinueButtonClickAsync_003Ed__57 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AutoGrindingSettingWindow _003C_003E4__this;

		public CancellationToken token;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<int>.Awaiter _003C_003Eu__2;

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
	private SubscribeButton subscribeButton;

	[SerializeField]
	[Space]
	private Toggle button1Status;

	[SerializeField]
	private Toggle button2Status;

	[SerializeField]
	private Toggle button3Status;

	[Space]
	[SerializeField]
	private List<GameObject> buttonRanksActive;

	[SerializeField]
	private List<GameObject> buttonRanksInactive;

	[Space]
	[SerializeField]
	private TMP_Text buttonPlayCost;

	[SerializeField]
	private TMP_Text countBattle;

	[SerializeField]
	private TMP_Text description;

	[Space]
	[SerializeField]
	private SwapStateButton minusButton;

	[SerializeField]
	private SwapStateButton plusButton;

	[SerializeField]
	private SwapStateButton playButton;

	[SerializeField]
	[Space]
	private GameObject buttonLoseBattleState;

	[SerializeField]
	private GameObject buttonMaxLevelState;

	[SerializeField]
	private GameObject buttonRestoreEnergyState;

	[SerializeField]
	private GameObject[] instantStates;

	[Space]
	[SerializeField]
	private CanvasGroup bottomPanel;

	[SerializeField]
	private GameObject subscriptionButton;

	[SerializeField]
	private GameObject shopStaminaState;

	private IFeatureAutoGrinding _featureAutoGrinding;

	private IFeatureResources _featureResources;

	private IFeatureMail _featureMail;

	private IFeatureAutoEquipDeck _featureAutoEquipDeck;

	private IFeatureSubscribe _featureSubscribe;

	private IFeaturePlayer _featurePlayer;

	private IFeatureDungeons _featureDungeons;

	private ConfigEnums.GameMode _gameModeType;

	private ConfigEnums.ResourceType _energyResourceType;

	private TopBarItem _topBarItem;

	private UniTask _onContinueTask;

	private bool _isInstantBattles;

	private Tween? _bottomPanelTween;

	private bool _prevAutoRefillStamina;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	private bool IsDungeonFactions => false;

	public override bool IsDataCanBeNull => false;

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

	protected override void AnimationShow(bool animated = true)
	{
	}

	protected override void AnimationHide(bool animated = true)
	{
	}

	public override void OnBack()
	{
	}

	public void OnStopFightIfDefeatButtonClick()
	{
	}

	public void OnStopFightIfMaxLevelButtonClick()
	{
	}

	public void OnAutoRefillStaminaButtonClick()
	{
	}

	public void OnEquipmentsRankButtonClick(int param)
	{
	}

	public void OnEquipmentsRankButtonMaxClick()
	{
	}

	public void OnMinusButtonClick()
	{
	}

	public void OnPlusButtonClick()
	{
	}

	public void OnMinButtonClick()
	{
	}

	public void OnMaxButtonClick()
	{
	}

	public void OnContinueButtonClick()
	{
	}

	[AsyncStateMachine(typeof(_003COnContinueButtonClickAsync_003Ed__57))]
	private UniTask OnContinueButtonClickAsync(CancellationToken token)
	{
		return default;
	}

	private void UpdateState()
	{
	}

	private void UpdateWindow()
	{
	}

	private void UpdateButtons()
	{
	}

	private void UpdateButtonRanks()
	{
	}

	public void ShowShop()
	{
	}

	private void ShowNotEnoughStamina()
	{
	}

	public void OnSubscriptionButtonClick()
	{
	}
}
