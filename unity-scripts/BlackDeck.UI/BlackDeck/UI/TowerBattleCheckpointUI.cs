using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace BlackDeck.UI;

public class TowerBattleCheckpointUI : BaseElement, ITowerBattleCheckpointUI
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CConfirmed_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerBattleCheckpointUI _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<bool>.Awaiter _003C_003Eu__2;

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
	private DefaultButton button;

	[Space]
	[SerializeField]
	private GameObject buttonEnableObject;

	[SerializeField]
	private GameObject buttonDisableObject;

	[Space]
	[SerializeField]
	private Canvas mainCanvas;

	[SerializeField]
	private CanvasGroup mainCanvasGroup;

	[Space]
	[SerializeField]
	private RectTransform[] positions;

	[SerializeField]
	[Space]
	private CanvasGroup timerCanvas;

	[SerializeField]
	private TMP_Text timerLabel;

	[SerializeField]
	private TMP_Text timerText;

	private IFeatureBattle _featureBattle;

	private IFeatureTutorial _featureTutorial;

	private readonly List<IBattleCard> _cards;

	private readonly List<IBattleCardUI> _cardsUI;

	private IBattleCard _selectedCard;

	private Tween _uiAnimation;

	private Tween _uiTimer;

	private readonly List<UnityAction> _actions;

	private float _timer;

	private bool _timerShow;

	private bool _isConfirmed;

	public bool IsOpen { get; private set; }

	public void Setup()
	{
	}

	public void Reset()
	{
	}

	public void Update()
	{
	}

	private void ShowTimer()
	{
	}

	private void HideTimer()
	{
	}

	private void StopTimer()
	{
	}

	public void Show(IReadOnlyList<IDeckCard> lootCards)
	{
	}

	private void Show()
	{
	}

	private void Hide()
	{
	}

	private void OnCardClicked(IBattleCard inSelectedCard, IBattleCardUI inSelectedCardUI)
	{
	}

	public void OnConfirmedClicked()
	{
	}

	private void RandomSelection()
	{
	}

	[AsyncStateMachine(typeof(_003CConfirmed_003Ed__36))]
	private UniTask Confirmed()
	{
		return default;
	}
}
