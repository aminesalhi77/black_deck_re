using System;
using System.Collections.Generic;

namespace BlackDeck.Battle;

public class BattleCardAbilityBase : IBattleCardAbilityBase
{
	private int _allyLimitPerTurn;

	private int _enemyLimitPerTurn;

	private int _allyLimitTriggersPerTurn;

	private int _enemyLimitTriggersPerTurn;

	public IBattleCard Owner { get; }

	public IBattleCard Source { get; }

	public IConfigAbilityBase Config { get; }

	public List<string> Tags => null;

	public int Turns { get; private set; }

	private int Limit { get; set; }

	private int TargetLimit { get; set; }

	public Guid Guid { get; }

	public virtual ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;

	public virtual IReadOnlyList<ConfigEnums.AbilityTriggerType> TriggerType => null;

	public BattleCardAbilityBase(IBattleCard owner, IBattleCard source, IConfigAbilityBase config)
	{
	}

	protected bool CheckUse(ConfigEnums.AbilityTriggerType triggerType)
	{
		return false;
	}

	public virtual IBattleCardEffect GenerateEffect(IBattleCard targetCard, BigNumber triggerValue, ConfigEnums.AbilityTriggerType triggerType, IReadOnlyList<IBattleCard> triggerCards)
	{
		return null;
	}

	public virtual bool CheckLimit()
	{
		return false;
	}

	public int GetCurrentLimit()
	{
		return 0;
	}

	public void NextTurn()
	{
	}

	public void Usage()
	{
	}

	public void Reset()
	{
	}

	public virtual void TargetUsageError()
	{
	}

	public void ValidateTurns()
	{
	}

	public void ResetTurns()
	{
	}

	public void ChangeTurns(int amount)
	{
	}

	public bool CheckChanceOnTrigger()
	{
		return false;
	}

	private bool IsPhaseOut()
	{
		return false;
	}

	private int GetLimitTriggersPerTurn()
	{
		return 0;
	}

	private int GetLimitPerTurn()
	{
		return 0;
	}

	protected void IncreaseLimits()
	{
	}

	protected bool CheckTriggerChance()
	{
		return false;
	}
}
