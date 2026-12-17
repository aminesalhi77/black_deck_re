using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

public class WindowControllerMiniGame : BaseWindowWithData<WindowDataMiniGame>
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass54_0
	{
		public Sequence moveInAttack;

		public Sequence moveOutAttack;

		internal bool _003CProcessAttack_003Eb__0()
		{
			return false;
		}

		internal bool _003CProcessAttack_003Eb__1()
		{
			return false;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CCommonLootClickHandlerAsync_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WindowControllerMiniGame _003C_003E4__this;

		public BaseLootMiniGame commonLoot;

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
	private struct _003CCompleteLastStep_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WindowControllerMiniGame _003C_003E4__this;

		public CancellationToken token;

		public string transformationImage;

		public IConfigLootFactorMiniGame lootFactor;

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
	private struct _003CProcessAttack_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WindowControllerMiniGame _003C_003E4__this;

		public CardMiniGame attackCard;

		public CardMiniGame defenceCard;

		public CancellationToken token;

		private _003C_003Ec__DisplayClass54_0 _003C_003E8__1;

		private Vector3 _003CbaseAttackPos_003E5__2;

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
	private struct _003CProcessAttackEnd_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WindowControllerMiniGame _003C_003E4__this;

		public CardMiniGame defenceCard;

		public CardMiniGame attackCard;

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
	private struct _003CProcessDefeat_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WindowControllerMiniGame _003C_003E4__this;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CProcessGame_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WindowControllerMiniGame _003C_003E4__this;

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
	private struct _003CProcessMove_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WindowControllerMiniGame _003C_003E4__this;

		public BattleStepMiniGame nextBattleStep;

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
	private struct _003CProcessStep_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WindowControllerMiniGame _003C_003E4__this;

		public CancellationToken token;

		private BattleStepMiniGame _003CnextStep_003E5__2;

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
	private struct _003CProcessVictory_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WindowControllerMiniGame _003C_003E4__this;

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

	[Header("Controller")]
	[SerializeField]
	private Transform _rootPanel;

	[SerializeField]
	private Transform _battlePanel;

	[SerializeField]
	private Transform _allyPanel;

	[SerializeField]
	private CanvasGroup _infoPanel;

	[SerializeField]
	private RectTransform _infoPanelLabel;

	[SerializeField]
	private GameObject _blockRaycastPanel;

	[SerializeField]
	private DefaultButton _leaveButton;

	private const float MOVE_DURATION = 2f;

	private CardMiniGame _allyCard;

	private CardMiniGame _selectedCard;

	private BattleStepMiniGame _currentBattleStep;

	private Queue<IConfigStepMiniGame> _stepQueue;

	private IReadOnlyList<IConfigStepMiniGame> _allSteps;

	private IFeatureMiniGames _featureMiniGames;

	private IFeatureLogin _featureLogin;

	private CancellationTokenSource _cancellationTokenSource;

	private Vector2 _startInfoPanelLabelLocalScale;

	private Vector2 _startRootPanelLocalPosition;

	private Tween _infoPanelTween;

	private readonly MinigameLogs _gameLog;

	private readonly List<BattleStepMiniGame> _battleSteps;

	private readonly List<Tween> _animations;

	private bool _isStepComplete;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	private bool IsBlockClickActive
	{
		set
		{
		}
	}

	private bool IsFirstStep => false;

	private bool IsLastStep => false;

	public override void OnCreate()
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

	public override void OnBack()
	{
	}

	public void OnDestroy()
	{
	}

	private void ShakeInfoPanel()
	{
	}

	private void ShowInfoPanel()
	{
	}

	private void HideInfoPanel()
	{
	}

	private void Leave()
	{
	}

	private void LeaveClickHandler()
	{
	}

	private void InitAllyCard(IConfigCardMiniGame cardConfig)
	{
	}

	[AsyncStateMachine(typeof(_003CProcessGame_003Ed__43))]
	private UniTask ProcessGame(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CProcessStep_003Ed__44))]
	private UniTask ProcessStep(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CProcessMove_003Ed__45))]
	private UniTask ProcessMove(BattleStepMiniGame nextBattleStep, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CProcessVictory_003Ed__46))]
	private UniTask ProcessVictory(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CProcessDefeat_003Ed__47))]
	private UniTask ProcessDefeat(CancellationToken token)
	{
		return default;
	}

	private void CommonLootClickHandler(BaseLootMiniGame commonLoot)
	{
	}

	[AsyncStateMachine(typeof(_003CCommonLootClickHandlerAsync_003Ed__49))]
	private UniTask CommonLootClickHandlerAsync(BaseLootMiniGame commonLoot, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCompleteLastStep_003Ed__50))]
	private UniTask CompleteLastStep(string transformationImage, IConfigLootFactorMiniGame lootFactor, CancellationToken token)
	{
		return default;
	}

	private void CardClickHandler(CardMiniGame card)
	{
	}

	private void SelectCard(CardMiniGame card)
	{
	}

	private bool CanWin(CardMiniGame attackCard, CardMiniGame enemyCard)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CProcessAttack_003Ed__54))]
	private UniTask ProcessAttack(CardMiniGame attackCard, CardMiniGame defenceCard, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CProcessAttackEnd_003Ed__55))]
	private UniTask ProcessAttackEnd(CardMiniGame attackCard, CardMiniGame defenceCard, CancellationToken token)
	{
		return default;
	}

	private void AddAnimation(Tween tween)
	{
	}
}
