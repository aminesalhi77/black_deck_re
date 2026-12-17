using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal class MissionConditionConfig : IConfigMissionCondition
{
	[SerializeField]
	internal string key;

	[SerializeField]
	internal ConfigEnums.ConditionCompare condition;

	[SerializeField]
	internal int value;

	[SerializeField]
	internal string stringValue;

	string IConfigMissionCondition.Key => null;

	string IConfigMissionCondition.StringValue => null;

	public MissionConditionConfig()
	{
	}

	public MissionConditionConfig(string conditionRaw)
	{
	}

	internal void SetValue(string sValue)
	{
	}

	internal int GetValue(string sValue)
	{
		return 0;
	}
}
