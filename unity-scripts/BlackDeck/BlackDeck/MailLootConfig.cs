using System;
using System.Runtime.Serialization;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using UnityEngine;

namespace BlackDeck;

[Serializable]
public class MailLootConfig : IDataLootConfig, ISerializationCallbackReceiver
{
	[JsonProperty("IsLimit")]
	public int limit;

	[JsonProperty("mode")]
	public ConfigEnums.LootMode mode;

	[JsonProperty("A")]
	public string parameterA;

	[JsonProperty("B")]
	public int parameterB;

	[JsonProperty("C")]
	public int parameterC;

	private ObscuredInt _obscuredLimit;

	private ObscuredInt _obscuredMode;

	private ObscuredString _obscuredParameterA;

	private ObscuredInt _obscuredParameterB;

	private ObscuredInt _obscuredParameterC;

	[JsonIgnore]
	public int Limit => 0;

	[JsonIgnore]
	public ConfigEnums.LootMode Mode => ConfigEnums.LootMode.Amount;

	[JsonIgnore]
	public string ParameterA => null;

	[JsonIgnore]
	public int ParameterB => 0;

	[JsonIgnore]
	public int ParameterC => 0;

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}

	[OnDeserialized]
	internal void OnAfterDeserialize(StreamingContext context)
	{
	}
}
