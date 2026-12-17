using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class MarketRefreshConfig : IConfigRefreshMarket, ISerializationCallbackReceiver
{
	[SerializeField]
	[FromCsv("Refresh minutes")]
	internal int cooldown;

	[SerializeField]
	[FromCsv("Refresh price gems")]
	internal int price;

	private ObscuredInt _obscuredPrice;

	int IConfigRefreshMarket.Cooldown => 0;

	int IConfigRefreshMarket.Price => 0;

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
