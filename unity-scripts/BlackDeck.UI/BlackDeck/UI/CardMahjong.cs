using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class CardMahjong : BaseElement
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CKill_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int damage;

		public CardMahjong _003C_003E4__this;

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
	private float flipDuration;

	[SerializeField]
	private Image cardBack;

	[SerializeField]
	private CardMiniGame cardMiniGame;

	[SerializeField]
	private CardBooster cardBooster;

	[SerializeField]
	private CardMahjong[] previousCards;

	private float _startCardBackAlpha;

	private Quaternion _startLocalRotation;

	private Tween _cardBackTween;

	private Tween _flipCardTween;

	public Action<CardMahjong> _onClick;

	public IConfigLootFactorMiniGame BusterConfig { get; private set; }

	public bool IsBooster { get; private set; }

	public bool IsDead { get; private set; }

	public bool IsCardOpen { get; private set; }

	public CardMiniGame CardMiniGame => null;

	public IConfigCardMiniGame Config { get; private set; }

	public override void OnCreate()
	{
	}

	public void SetupCard(IConfigCardMiniGame cardConfig, Action<CardMahjong> onClick)
	{
	}

	public override void ResetElement()
	{
	}

	public void Dissolve()
	{
	}

	[AsyncStateMachine(typeof(_003CKill_003Ed__36))]
	public UniTask Kill(int damage, CancellationToken token)
	{
		return default;
	}

	public bool TryFlipCard()
	{
		return false;
	}

	private void OnCardClick(CardMiniGame card)
	{
	}

	private void FlipCard()
	{
	}

	private void OnDrawGizmos()
	{
	}
}
