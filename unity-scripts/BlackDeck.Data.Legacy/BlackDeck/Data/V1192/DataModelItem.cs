using System;
using Newtonsoft.Json;
using UnityEngine;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataModelItem
{
	[SerializeField]
	[JsonProperty("i")]
	public ConfigEnums.GameItemType ItemType;

	[SerializeField]
	[JsonProperty("r")]
	public ConfigEnums.ResourceType ResourceType;

	[SerializeField]
	[JsonProperty("d")]
	public string ItemID;

	[JsonProperty("a")]
	[SerializeField]
	public int Amount;

	[SerializeField]
	[JsonProperty("e")]
	public DataModelEquipment Equipment;

	[JsonProperty("pl")]
	[SerializeField]
	public PackageGenerateLoot PackageGenerateLoot;

	public DataModelItem()
	{
	}

	public DataModelItem(ConfigEnums.GameItemType itemType, ConfigEnums.ResourceType resourceType, string itemID, int amount, bool isNFT = false)
	{
	}

	public DataModelItem(ConfigEnums.GameItemType itemType, ConfigEnums.ResourceType resourceType, string itemID, int amount, DataModelEquipment equipment, PackageGenerateLoot packageGenerateLoot)
	{
	}

	public DataModelItem(DataModelItem other)
	{
	}

	public DataModelItem(DataModelEquipment equipment, int amount)
	{
	}
}
