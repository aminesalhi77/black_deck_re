using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal class ConfigStatisticCondition : IConfigStatisticCondition
{
	private static readonly Dictionary<string, ConfigEnums.ConditionCompare> Operators;

	[SerializeField]
	private string key;

	[SerializeField]
	private ConfigEnums.ConditionCompare condition;

	[SerializeField]
	private int targetValue;

	public string Key => null;

	public int TargetValue => 0;

	public ConfigEnums.ConditionCompare Condition => ConfigEnums.ConditionCompare.Equal;

	internal ConfigStatisticCondition()
	{
	}

	internal ConfigStatisticCondition(string raw)
	{
	}

	public bool Check(int value)
	{
		return false;
	}

	private string GetOperator(string raw)
	{
		return null;
	}
}
