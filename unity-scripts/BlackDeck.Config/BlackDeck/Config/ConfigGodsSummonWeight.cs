using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigGodsSummonWeight : IConfigGodsSummonWeight, ISerializationCallbackReceiver
{
	[SerializeField]
	internal int amount;

	[SerializeField]
	internal int weight;

	private ObscuredInt _obscuredAmount;

	private ObscuredInt _obscuredWeight;

	public int Amount => 0;

	public int Weight => 0;

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
