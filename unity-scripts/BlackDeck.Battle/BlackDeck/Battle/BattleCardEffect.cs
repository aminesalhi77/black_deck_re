using System;
using System.Collections.Generic;

namespace BlackDeck.Battle;

public class BattleCardEffect : IBattleCardEffect, IBattleDataCardEffect
{
	private BigNumber _value;

	private BigNumber _effectCapValue;

	public ConfigEnums.AbilityType Type { get; }

	public ConfigEnums.AbilityPhaseOutType PhaseOutType => ConfigEnums.AbilityPhaseOutType.None;

	public ConfigEnums.AbilityType SuppressType { get; private set; }

	public ConfigEnums.AbilityDurationType DurationType => ConfigEnums.AbilityDurationType.Turn;

	public Guid Guid { get; }

	public string TargetCardId => null;

	public bool IsTargetCardEnemy => false;

	public string SourceCardId => null;

	public List<string> Tags { get; }

	public IBattleCard Owner { get; }

	public IBattleCard Target { get; }

	public IBattleCard Source { get; }

	public IDeckCard SourceOrigin { get; }

	public IDeckCard TargetOrigin { get; }

	public IBattleCardAbilityBase Ability { get; }

	public ConfigEnums.AbilityTriggerType TriggerType { get; }

	public IReadOnlyList<IBattleCard> TriggerCards { get; }

	public bool IsPause { get; private set; }

	public int Turn { get; private set; }

	public int Duration { get; private set; }

	public bool RemoveOnDeath { get; }

	public int Parameter { get; set; }

	public BigNumber Value
	{
		get
		{
			return default;
		}
		private set
		{
		}
	}

	public bool StaticValue { get; }

	public void RemoveValue()
	{
	}

	public void UpdateEffectCapValue(BigNumber effectCapValue, BigNumber newEffectValue)
	{
	}

	public void ForceUpdateDuration(int duration)
	{
	}

	public void UpdateValue()
	{
	}

	public void ForceUpdateValue(BigNumber value)
	{
	}

	public void PauseEffect(bool isPause)
	{
	}

	public void TurnCompleted()
	{
	}

	public bool EffectIsEnded()
	{
		return false;
	}

	public bool IsShockableEffect()
	{
		return false;
	}

	public void SetSuppressType(ConfigEnums.AbilityType suppressType)
	{
	}

	private void CalculateValue()
	{
	}

	private void ModifyValue()
	{
	}

	private void ModifyDuration()
	{
	}

	private IBattleCardState GetTriggerCardState()
	{
		return null;
	}

	private void RoundValue(BigNumber strength)
	{
	}

	public BattleCardEffect(ConfigEnums.AbilityType type, IBattleCardEffect effect, ConfigEnums.AbilityTriggerType triggerType)
	{
	}

	public BattleCardEffect(ConfigEnums.AbilityType type, IBattleCard owner, IBattleCard source, IBattleCard target, BigNumber effectValue, ConfigEnums.AbilityTriggerType triggerType)
	{
	}

	public BattleCardEffect(List<string> tags, IBattleCard owner, IBattleCard source, IBattleCard target, IBattleCardAbilityBase ability, BigNumber triggerValue, ConfigEnums.AbilityTriggerType triggerType, IReadOnlyList<IBattleCard> triggerCards, int overrideDuration = -1)
	{
	}
}
