using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.Battle;

public class BattleLogicsAds
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CAdResurrect_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleLogicsAds _003C_003E4__this;

		public RectTransform rectTransform;

		public IBattleCard card;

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
	private struct _003CUpdateAdResurrectCard_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ConfigEnums.BattleTeamType battleTeamType;

		public BattleLogicsAds _003C_003E4__this;

		private float _003Cdelay_003E5__2;

		private Cysharp.Threading.Tasks.YieldAwaitable.Awaiter _003C_003Eu__1;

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

	private readonly BattleLogics _controller;

	private int _turnNumberAdWasShown;

	private bool _isAdCardVidible;

	private IFeatureAdRewards FeatureAdRewards => null;

	private IFeatureApplication FeatureApplication => null;

	private IBattleLogicsFields Fields => null;

	public BattleLogicsAds(BattleLogics controller)
	{
	}

	[AsyncStateMachine(typeof(_003CAdResurrect_003Ed__10))]
	public UniTask AdResurrect(IBattleCard card, RectTransform rectTransform)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CUpdateAdResurrectCard_003Ed__11))]
	public UniTask UpdateAdResurrectCard(ConfigEnums.BattleTeamType battleTeamType)
	{
		return default;
	}

	public void HideAdResurrectCard()
	{
	}

	private bool TryPlaceAdResurrectCard(float delay)
	{
		return false;
	}

	private BigNumber GetCardPower(IEnumerable<IBattleCard> cards)
	{
		return default;
	}
}
