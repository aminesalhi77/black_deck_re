using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace BlackDeck.Config;

[Serializable]
public class ItemGenerationWeightConfig : IConfigItemGenerationWeight
{
	[SerializeField]
	[FormerlySerializedAs("_id")]
	private string id;

	[SerializeField]
	[FormerlySerializedAs("_type")]
	private ConfigEnums.WeightItemType type;

	[FormerlySerializedAs("_filterType")]
	[SerializeField]
	private ConfigEnums.WeightFilterType filterType;

	[FormerlySerializedAs("_filter")]
	[SerializeField]
	private string filter;

	[SerializeField]
	[FormerlySerializedAs("_weights")]
	private List<Weight> weights;

	public string Id => null;

	public ConfigEnums.WeightItemType Type => ConfigEnums.WeightItemType.None;

	public ConfigEnums.WeightFilterType FilterType => ConfigEnums.WeightFilterType.None;

	public string Filter => null;

	public IReadOnlyList<IWeight> Weights => null;

	public ItemGenerationWeightConfig(string[] value)
	{
	}

	public string GetRandomValue(List<string> ignoreValue, IGameRandom random)
	{
		return null;
	}
}
