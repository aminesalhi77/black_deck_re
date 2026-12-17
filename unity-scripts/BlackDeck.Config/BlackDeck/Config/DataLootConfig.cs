using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class DataLootConfig : IDataLootConfig, ISerializationCallbackReceiver
{
	[SerializeField]
	private int limit;

	[FromCsv("Loot mode")]
	[SerializeField]
	private ConfigEnums.LootMode mode;

	[SerializeField]
	[FromCsv("Parameter A")]
	private string parameterA;

	[FromCsv("Parameter B")]
	[SerializeField]
	private int parameterB;

	[FromCsv("Parameter C")]
	[SerializeField]
	private int parameterC;

	private ObscuredInt _obscuredMode;

	private ObscuredString _obscuredParameterA;

	private ObscuredInt _obscuredParameterB;

	private ObscuredInt _obscuredParameterC;

	private ObscuredInt _obscuredLimit;

	public int Limit => 0;

	[JsonProperty("mode")]
	public ConfigEnums.LootMode Mode => ConfigEnums.LootMode.Amount;

	[JsonProperty("A")]
	public string ParameterA => null;

	[JsonProperty("B")]
	public int ParameterB => 0;

	[JsonProperty("C")]
	public int ParameterC => 0;

	internal static DataLootConfig Create(params string[] values)
	{
		return null;
	}

	internal static DataLootConfig Create(IReadOnlyList<string> dataString, int startIndex)
	{
		return null;
	}

	internal static List<DataLootConfig> CreateList(IReadOnlyList<string> dataString, int startIndex)
	{
		return null;
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}

	public DataLootConfig Clone()
	{
		return null;
	}

	private void EncryptData()
	{
	}
}
