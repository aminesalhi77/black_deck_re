using System;
using System.Collections.Generic;

namespace BlackDeck;

public interface IBattleCardEffect : IBattleDataCardEffect
{
	ConfigEnums.AbilityType Type { get; }

	ConfigEnums.AbilityPhaseOutType PhaseOutType { get; }

	ConfigEnums.AbilityType SuppressType { get; }

	ConfigEnums.AbilityDurationType DurationType { get; }

	Guid Guid { get; }

	new List<string> Tags { get; }

	IBattleCard Owner { get; }

	IBattleCard Target { get; }

	IBattleCard Source { get; }

	IDeckCard SourceOrigin { get; }

	IDeckCard TargetOrigin { get; }

	IBattleCardAbilityBase Ability { get; }

	ConfigEnums.AbilityTriggerType TriggerType { get; }

	IReadOnlyList<IBattleCard> TriggerCards { get; }

	bool IsPause { get; }

	int Turn { get; }

	int Duration { get; }

	bool RemoveOnDeath { get; }

	int Parameter { get; set; }

	BigNumber Value { get; }

	bool StaticValue { get; }

	void RemoveValue();

	void UpdateEffectCapValue(BigNumber effectCap, BigNumber newEffectValue);

	void ForceUpdateDuration(int duration);

	void UpdateValue();

	void ForceUpdateValue(BigNumber value);

	void PauseEffect(bool isPause);

	void TurnCompleted();

	bool EffectIsEnded();

	bool IsShockableEffect();

	void SetSuppressType(ConfigEnums.AbilityType suppressType);
}
