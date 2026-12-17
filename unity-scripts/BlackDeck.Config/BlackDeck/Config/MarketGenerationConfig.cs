using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace BlackDeck.Config;

[Serializable]
public class MarketGenerationConfig : IConfigMarketGeneration
{
	[FromCsv("%Generation")]
	[SerializeField]
	private string id;

	[FormerlySerializedAs("minSLot")]
	[SerializeField]
	[FromCsv("MinSlot")]
	private int minSlot;

	[SerializeField]
	[FromCsv("MaxSlot")]
	private int maxSlot;

	[FromCsv("Weight")]
	[SerializeField]
	private int weight;

	[FromCsv("IsUnique")]
	[SerializeField]
	private bool isUnique;

	[FromCsv("PriceSelector")]
	[SerializeField]
	private string priceSelector;

	[FromCsv("GenerationCap")]
	[SerializeField]
	[FormerlySerializedAs("generationCup")]
	private int generationCap;

	[FromCsv("MonthlyCap")]
	[SerializeField]
	private int monthlyCap;

	[SerializeField]
	private List<DataLootConfig> loot;

	string IConfigMarketGeneration.Id => null;

	int IConfigMarketGeneration.MinSLot => 0;

	int IConfigMarketGeneration.MaxSlot => 0;

	int IConfigMarketGeneration.Weight => 0;

	bool IConfigMarketGeneration.IsUnique => false;

	string IConfigMarketGeneration.PriceSelector => null;

	int IConfigMarketGeneration.MonthlyCap => 0;

	IReadOnlyList<IDataLootConfig> IConfigMarketGeneration.Loot => null;

	int IConfigMarketGeneration.GenerationCup => 0;

	public MarketGenerationConfig(List<DataLootConfig> items)
	{
	}
}
