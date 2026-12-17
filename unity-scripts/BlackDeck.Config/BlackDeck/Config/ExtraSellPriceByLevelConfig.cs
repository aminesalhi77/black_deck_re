using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal class ExtraSellPriceByLevelConfig : ISerializationCallbackReceiver
{
	[SerializeField]
	private int level;

	[SerializeField]
	private int price;

	private ObscuredInt _obscuredLevel;

	private ObscuredInt _obscuredPrice;

	public int Level => 0;

	public int Price => 0;

	public ExtraSellPriceByLevelConfig(int level, int price)
	{
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
