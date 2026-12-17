using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class DataSegmentCondition : IDataSegmentCondition
{
	[SerializeField]
	private ConfigEnums.ConditionCompare segmentConditionCompare;

	[SerializeField]
	private string statistic;

	[SerializeField]
	private string value;

	public string Statistic => null;

	public ConfigEnums.ConditionCompare Operation => ConfigEnums.ConditionCompare.Equal;

	public string Value => null;
}
