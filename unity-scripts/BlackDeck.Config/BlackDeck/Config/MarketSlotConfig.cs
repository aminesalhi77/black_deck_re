using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class MarketSlotConfig : IConfigMarketSlot, ISerializationCallbackReceiver
{
	[SerializeField]
	[FromCsv("Unlock type")]
	private ConfigEnums.ResourceType resourceType;

	[SerializeField]
	[FromCsv("Unlock price")]
	private int price;

	private ObscuredInt _obscuredResourceType;

	private ObscuredInt _obscuredPrice;

	ConfigEnums.ResourceType IConfigMarketSlot.ResourceType => ConfigEnums.ResourceType.Experience;

	int IConfigMarketSlot.Price => 0;

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
