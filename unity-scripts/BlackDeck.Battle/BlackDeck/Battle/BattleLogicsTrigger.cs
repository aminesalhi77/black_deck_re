using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Battle;

public class BattleLogicsTrigger : IBattleLogicsTrigger
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CExecuteTriggerOnCardParry_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleLogicsTrigger _003C_003E4__this;

		public IBattleCard targetCard;

		public IBattleCardEffect effect;

		public BigNumber triggerValue;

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

	private readonly BattleLogics _controller;

	private BigNumber _chainDamagePower;

	private IBattleCard _chainDamageAttackCard;

	private ConfigEnums.BattleTeamType? _chainDamageTargetTeamType;

	public BattleLogicsTrigger(BattleLogics controller)
	{
	}

	public void ExecuteTrigger(IBattleCard targetCard, List<IBattleCard> cardsValue, BigNumber triggerValue, ConfigEnums.AbilityTriggerType triggerType)
	{
	}

	public void ExecuteTrigger(List<IBattleCard> targetCards, IBattleCard cardValue, BigNumber triggerValue, ConfigEnums.AbilityTriggerType triggerType)
	{
	}

	public List<IBattleCardEffect> PreExecuteTrigger(IBattleCard targetCard, List<IBattleCard> cardsValue, BigNumber triggerValue, ConfigEnums.AbilityTriggerType triggerType)
	{
		return null;
	}

	public List<IBattleCardEffect> PreExecuteTrigger(List<IBattleCard> targetCards, IBattleCard cardValue, BigNumber triggerValue, ConfigEnums.AbilityTriggerType triggerType)
	{
		return null;
	}

	private IReadOnlyList<IBattleCardEffect> GenerateEffects(IReadOnlyList<IBattleCardAbilityBase> abilities, List<IBattleCard> cardsValue, BigNumber triggerValue, ConfigEnums.AbilityTriggerType triggerType)
	{
		return null;
	}

	private void TryForceApplyDistributeAbility(ConfigEnums.AbilityTriggerType triggerType, ref List<IBattleCardEffect> effects)
	{
	}

	private void TryExecuteImmediatelyAbilities(IReadOnlyList<IBattleCardAbilityBase> abilities, List<IBattleCard> cardsValue, BigNumber triggerValue, ConfigEnums.AbilityTriggerType triggerType)
	{
	}

	private void TryExecuteImmediatelyEffects(ref List<IBattleCardEffect> effects)
	{
	}

	private void CheckAbilityUsage(IBattleCardAbilityBase ability, bool wasUsed)
	{
	}

	public void ExecuteTriggerOnStatic(IBattleCard targetCard = null)
	{
	}

	public void ExecuteTriggerOnSpawn(IBattleCard targetCard)
	{
	}

	public void ExecuteTriggerOnStartBattle()
	{
	}

	public void ExecuteTriggerOnCardDamage(IBattleCard targetCard, IBattleCardEffect effect, BigNumber overFlowValue)
	{
	}

	[AsyncStateMachine(typeof(_003CExecuteTriggerOnCardParry_003Ed__15))]
	public UniTask ExecuteTriggerOnCardParry(IBattleCard targetCard, IBattleCardEffect effect, BigNumber triggerValue)
	{
		return default;
	}

	public void ExecuteTriggerOnShieldBreak(IBattleCard targetCard, bool isPenetrated)
	{
	}

	public void ExecuteTriggerOnTransformation(IBattleCard targetCard)
	{
	}

	public void ExecuteTriggerOnPhaseIn(IBattleCard targetCard)
	{
	}

	public void ExecuteTriggerOnCardDeath(IBattleCard targetCard, IReadOnlyList<IBattleCardEffect> effects, bool exile, ref bool deadTriggerExecuted)
	{
	}

	public void ExecuteTriggerOnCreate(IBattleCard targetCard)
	{
	}

	public void ExecuteTriggerOnTrigger(IBattleCardEffect effect)
	{
	}

	public void ExecuteTriggerOnDistribute(IBattleCardAbilityBase ability)
	{
	}

	public void ExecuteTriggerOnReincarnate(IBattleCard targetCard)
	{
	}

	public void ExecuteUpdateCardsState(IBattleCard removeCard)
	{
	}

	public void ExecuteChainDamage(IBattleCard attackCard, IBattleCard targetCard, bool isFirst, IBattleCardEffect previousEffect)
	{
	}
}
