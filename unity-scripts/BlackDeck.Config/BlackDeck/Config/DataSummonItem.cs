using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class DataSummonItem : IDataSummonItem, ISerializationCallbackReceiver
{
	[Serializable]
	public class SummonIndex : ISummonIndex, IComparable<SummonIndex>, ISerializationCallbackReceiver
	{
		[SerializeField]
		private float weight;

		[SerializeField]
		private int index;

		private ObscuredFloat _obscuredWeight;

		private ObscuredInt _obscuredIndex;

		[JsonProperty("weight")]
		public float Weight => 0f;

		[JsonProperty("index")]
		public int Index => 0;

		public SummonIndex(float weight, int index)
		{
		}

		public int CompareTo(SummonIndex other)
		{
			return 0;
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}

	[SerializeField]
	private ConfigEnums.SummonRarityType rarity;

	[SerializeField]
	[Space]
	private float firstCycleMultiplier;

	[SerializeField]
	private List<SummonIndex> indexesWeights;

	[Space]
	[SerializeField]
	private List<string> cards;

	private ObscuredFloat _obscuredWeightsSum;

	private ObscuredInt _obscuredRarity;

	[JsonProperty("indexWeights")]
	public IReadOnlyList<ISummonIndex> IndexWeights => null;

	[JsonProperty("firstCycleMult")]
	public float FirstCycleMultiplier => 0f;

	[JsonProperty("weightsSum")]
	public float WeightsSum => 0f;

	[JsonProperty("rarity")]
	public ConfigEnums.SummonRarityType Rarity => ConfigEnums.SummonRarityType.UnitCommon;

	[JsonProperty("cards")]
	public IReadOnlyList<string> Cards => null;

	public void AddIndexWeight(float weight, int index)
	{
	}

	public void SortIndexesWeights()
	{
	}

	public DataSummonItem()
	{
	}

	public DataSummonItem(ConfigEnums.SummonRarityType rarity, float firstCycleMultiplier, List<string> cards)
	{
	}

	public DataSummonItem(float firstCycleMultiplier, List<SummonIndex> indexesWeights, ConfigEnums.SummonRarityType rarity)
	{
	}

	public int GetFirstCycleIndex(IGameRandom random)
	{
		return 0;
	}

	public int GetRandomIndex(IGameRandom random)
	{
		return 0;
	}

	public float GetChance()
	{
		return 0f;
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
