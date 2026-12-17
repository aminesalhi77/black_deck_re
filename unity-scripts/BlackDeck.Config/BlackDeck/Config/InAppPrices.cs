using System;
using System.Runtime.Serialization;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Scripting;

namespace BlackDeck.Config;

[Serializable]
[Preserve]
public class InAppPrices : IInAppPrices, ISerializationCallbackReceiver
{
	[JsonProperty]
	[FromCsv("Product ID")]
	[SerializeField]
	private string id;

	[JsonProperty]
	[FromCsv("Price")]
	[SerializeField]
	private float price;

	[JsonIgnore]
	private ObscuredFloat _obscuredPrice;

	[JsonIgnore]
	string IInAppPrices.Id => null;

	[JsonIgnore]
	float IInAppPrices.Price => 0f;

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
