using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Battle;

public class BattleLogicsDelivery : IBattleLogicsDelivery
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass15_0
	{
		public BattleLogicsDelivery _003C_003E4__this;

		public IBattleCard attackCard;

		public bool animationComplete;

		public IBattleCard targetCard;

		public List<IBattleCardEffect> effect1;

		public bool isNeedRetaliate;

		public List<IBattleCardEffect> effect2;

		public List<IBattleCardEffect> effects;

		internal bool _003CStartMove_003Eb__4()
		{
			return false;
		}

		internal bool _003CStartMove_003Eb__5()
		{
			return false;
		}

		internal BigNumber _003CStartMove_003Eb__0(BigNumber x, IBattleCard card)
		{
			return default;
		}

		internal void _003CStartMove_003Eb__6()
		{
		}

		internal void _003CStartMove_003Eb__2()
		{
		}

		internal bool _003CStartMove_003Eb__7()
		{
			return false;
		}

		internal bool _003CStartMove_003Eb__8()
		{
			return false;
		}

		internal bool _003CStartMove_003Eb__9()
		{
			return false;
		}

		internal bool _003CStartMove_003Eb__10()
		{
			return false;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CDeliveryEffectStart_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public List<IBattleCardEffect> effects;

		public BattleLogicsDelivery _003C_003E4__this;

		private List<string> _003CdeliveryKeys_003E5__2;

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
	private struct _003CStartMove_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BattleLogicsDelivery _003C_003E4__this;

		public IBattleCard attackCard;

		public IBattleCard targetCard;

		private _003C_003Ec__DisplayClass15_0 _003C_003E8__1;

		private string _003CdeliveryKey_003E5__2;

		private List<IBattleCard> _003CtargetCards_003E5__3;

		private BigNumber _003CdamageToTargets_003E5__4;

		private BigNumber _003CdamageToAttacker_003E5__5;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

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

	private bool _deliveryEffectInProgress;

	private int _deliveryEffectProcessingCount;

	private readonly List<List<IBattleCardEffect>> _cardEffectsOrder;

	public bool IsDeliveryEffectInProgress => false;

	public BattleLogicsDelivery(BattleLogics controller)
	{
	}

	public void Reset()
	{
	}

	[AsyncStateMachine(typeof(_003CDeliveryEffectStart_003Ed__8))]
	public UniTask DeliveryEffectStart(List<IBattleCardEffect> effects)
	{
		return default;
	}

	public void DeliveryChainDamageEffect(List<IBattleCardEffect> effects, IBattleCard fxStartPosCard = null)
	{
	}

	private void DeliveryEffectProcessing(List<IBattleCardEffect> cardEffects, bool needDelivery, IBattleCard fxStartPosCard = null, bool isRetaliate = false)
	{
	}

	private void DeliveryEffectFinish(IBattleCard targetCard, IBattleCard ownerCard, List<IBattleCardEffect> effects, Action afterDelivery, bool needDelivery, IBattleCard fxStartPosCard = null, bool isRetaliate = false)
	{
	}

	public void AddEffect(IBattleCard targetCard, IBattleCard ownerCard, List<IBattleCardEffect> effects, bool isRetaliate = false)
	{
	}

	private void DeliveryEffectFinish(IBattleCardEffect effect)
	{
	}

	private void EffectFinish(IBattleCardEffect effect)
	{
	}

	[AsyncStateMachine(typeof(_003CStartMove_003Ed__15))]
	public UniTask<bool> StartMove(IBattleCard attackCard, IBattleCard targetCard)
	{
		return default;
	}

	private bool IsRemoveEffect(IBattleCardEffect effect)
	{
		return false;
	}

	private IBattleCardEffect GetTrampleEffect(IBattleCard attackCard, IBattleCard targetCard, IReadOnlyList<IBattleCard> targetCards)
	{
		return null;
	}

	private List<IBattleCardEffect> CombineEffects(ref List<IBattleCardEffect> effects)
	{
		return null;
	}

	private int RemoveBadStatusEffect(ref List<IBattleCardEffect> effects)
	{
		return 0;
	}

	private static void GetEffectByType(IEnumerable<IBattleCardEffect> effects, out ConfigEnums.ParticleArrowType arrow, out ConfigEnums.CardParticleEffectsType particle, bool isAttack)
	{
		arrow = default;
		particle = default;
	}

	private static void GetEffectByType(IBattleCardEffect effect, ref ConfigEnums.ParticleArrowType arrow, ref ConfigEnums.CardParticleEffectsType particle, bool isAttack)
	{
	}
}
