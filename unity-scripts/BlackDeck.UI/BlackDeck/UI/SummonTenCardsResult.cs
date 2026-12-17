using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class SummonTenCardsResult : SummonCardsResultBase
{
	private enum State
	{
		Hide = 0,
		ShowCards = 1,
		Skip = 2,
		ShowUI = 3
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CShowCardsAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SummonTenCardsResult _003C_003E4__this;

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
	private CanvasGroup uiCanvasGroup;

	[SerializeField]
	private TopPanel topPanel;

	[SerializeField]
	private List<SummonRotateCard> summonCards;

	[SerializeField]
	private GameObject summonButtonState;

	[SerializeField]
	private SummonButton summonButton;

	[SerializeField]
	private float showDelay;

	[SerializeField]
	private float fadeDuration;

	private State _state;

	[CompilerGenerated]
	private Action m_OnShowCards;

	[CompilerGenerated]
	private Action m_OnShowUI;

	public override SummonButton SummonButton => null;

	public override SummonButton AdSummonButton => null;

	public override float ShowDelay => 0f;

	public override float FadeDuration => 0f;

	public event Action OnShowCards
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action OnShowUI
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public override void OnCreate()
	{
	}

	public override void Setup(string chipCurrency, IReadOnlyList<ISummonItem> summonItems, SummonButton? otherSummonButton, SummonButton? otherAdSummonButton, bool isForceChip)
	{
	}

	public override void ResetElement()
	{
	}

	public override void Show()
	{
	}

	public override void Skip()
	{
	}

	public override void Hide(bool isFast = false)
	{
	}

	[AsyncStateMachine(typeof(_003CShowCardsAsync_003Ed__29))]
	private UniTask ShowCardsAsync(CancellationToken token)
	{
		return default;
	}

	private void ShowCardsNow()
	{
	}

	private void OpenCards()
	{
	}

	private void ShowUI()
	{
	}

	private void OnOpenSummonCard()
	{
	}

	private void OnTapSummonCard(IConfigCard? configCard)
	{
	}

	private void PlaySound(bool isLegendary)
	{
	}
}
