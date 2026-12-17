using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigWheelOfFortuneItem : IConfigWheelOfFortuneItem, IDataLootConfig, ISerializationCallbackReceiver
{
	[SerializeField]
	[FromCsv("Loot mode")]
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

	[SerializeField]
	[FromCsv("Weight")]
	private int weight;

	private ObscuredInt _obscuredMode;

	private ObscuredString _obscuredParameterA;

	private ObscuredInt _obscuredParameterB;

	private ObscuredInt _obscuredParameterC;

	private ObscuredInt _obscuredWeight;

	public int Weight => 0;

	public int Quantity => 0;

	public int Limit => 0;

	public ConfigEnums.LootMode Mode => ConfigEnums.LootMode.Amount;

	public string ParameterA => null;

	public int ParameterB => 0;

	public int ParameterC => 0;

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
