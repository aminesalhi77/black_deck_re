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

public class SummonOneCardResult : SummonCardsResultBase
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CShowAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SummonOneCardResult _003C_003E4__this;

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
	private SummonCardUI summonCard;

	[SerializeField]
	private SummonButton summonOneButton1;

	[SerializeField]
	private SummonButton summonOneButtonAd;

	[SerializeField]
	private SummonButton summonTwoButton;

	[SerializeField]
	private SummonButton summonTwoAdButton;

	[SerializeField]
	private GameObject oneButtonState;

	[SerializeField]
	private GameObject twoButtonsState;

	[SerializeField]
	private GameObject oneButton1State;

	[SerializeField]
	private GameObject oneButtonAdState;

	[SerializeField]
	private float showDelay;

	[SerializeField]
	private float fadeDuration;

	private bool _isShow;

	private SummonCardItem _summonCardItem;

	private SummonButton _summonButton;

	private SummonButton _adSummonButton;

	[CompilerGenerated]
	private Action m_OnShowUI;

	public override SummonButton SummonButton => null;

	public override SummonButton AdSummonButton => null;

	public override float ShowDelay => 0f;

	public override float FadeDuration => 0f;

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

	[AsyncStateMachine(typeof(_003CShowAsync_003Ed__33))]
	private UniTask ShowAsync(CancellationToken token)
	{
		return default;
	}

	private void ShowNow()
	{
	}
}
