using System;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class GameItemWeight : IGameItemWeight, ISerializationCallbackReceiver
{
	[JsonProperty("w")]
	[SerializeField]
	private float weight;

	[SerializeField]
	[JsonProperty("item")]
	private DataLootConfig item;

	private ObscuredFloat _obscuredWeight;

	public float Weight => 0f;

	public IDataLootConfig Item => null;

	public GameItemWeight(float weight, DataLootConfig item)
	{
	}

	public void SetWeight(float newWeight)
	{
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}

	private void EncryptData()
	{
	}
}
