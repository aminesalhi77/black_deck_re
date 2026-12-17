using System;
using System.Collections.Generic;

namespace BlackDeck;

public interface IBattleCardAbilityBase
{
	IBattleCard Owner { get; }

	IBattleCard Source { get; }

	IConfigAbilityBase Config { get; }

	List<string> Tags { get; }

	Guid Guid { get; }

	int Turns { get; }

	ConfigEnums.AbilityType AbilityType { get; }

	IReadOnlyList<ConfigEnums.AbilityTriggerType> TriggerType { get; }

	IBattleCardEffect GenerateEffect(IBattleCard targetCard, BigNumber triggerValue, ConfigEnums.AbilityTriggerType triggerType, IReadOnlyList<IBattleCard> triggerCards);

	bool CheckLimit();

	int GetCurrentLimit();

	void NextTurn();

	void Usage();

	void TargetUsageError();

	void ResetTurns();

	void ValidateTurns();

	void ChangeTurns(int amount);

	bool CheckChanceOnTrigger();
}
