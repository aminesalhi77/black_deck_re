using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class DataSummonPanelConfig : IDataSummonPanelConfig, ISerializationCallbackReceiver
{
	[SerializeField]
	private string name;

	[Space]
	[SerializeField]
	private List<DataSummonItem> items;

	[SerializeField]
	private int price;

	[SerializeField]
	private int price10;

	private ObscuredInt _obscuredPrice;

	private ObscuredInt _obscuredPrice10;

	[JsonProperty("name")]
	public string Name => null;

	[JsonProperty("items")]
	public IReadOnlyList<IDataSummonItem> Items => null;

	[JsonProperty("price")]
	public int Price => 0;

	[JsonProperty("priceGem10")]
	public int Price10 => 0;

	public DataSummonPanelConfig()
	{
	}

	internal DataSummonPanelConfig(string name, List<DataSummonItem> items, int price, int price10 = -1)
	{
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
