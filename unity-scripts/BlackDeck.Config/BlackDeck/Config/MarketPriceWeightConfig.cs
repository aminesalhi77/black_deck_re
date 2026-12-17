using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class MarketPriceWeightConfig : IConfigMarketPriceWeight, ISerializationCallbackReceiver
{
	[SerializeField]
	[FromCsv("Price")]
	private int price;

	[FromCsv("Weight")]
	[SerializeField]
	private int weight;

	private ObscuredInt _obscuredPrice;

	private ObscuredInt _obscuredWeight;

	public int Price => 0;

	public int Weight => 0;

	public MarketPriceWeightConfig(int price, int weight)
	{
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
