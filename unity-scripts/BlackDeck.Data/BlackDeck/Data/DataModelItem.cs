using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;
using UnityEngine;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelItem : DataModelBase, IDataModelItem
{
	[JsonProperty("i")]
	[SerializeField]
	public ConfigEnums.GameItemType ItemType;

	[SerializeField]
	[JsonProperty("r")]
	public ConfigEnums.ResourceType ResourceType;

	[SerializeField]
	[JsonProperty("d")]
	public string ItemID;

	[JsonProperty("a")]
	[SerializeField]
	public ObscuredInt Amount;

	[SerializeField]
	[JsonProperty("e")]
	public DataModelEquipment Equipment;

	[SerializeField]
	[JsonProperty("pl")]
	public PackageGenerateLoot PackageGenerateLoot;

	[JsonIgnore]
	private int calculateItemOrder;

	[JsonIgnore]
	ConfigEnums.GameItemType IDataModelItem.GetItemType => ConfigEnums.GameItemType.None;

	[JsonIgnore]
	ConfigEnums.ResourceType IDataModelItem.GetResourceType => ConfigEnums.ResourceType.Experience;

	[JsonIgnore]
	string IDataModelItem.GetItemID => null;

	[JsonIgnore]
	int IDataModelItem.GetAmount => 0;

	[JsonIgnore]
	IDataModelEquipment IDataModelItem.Equipment => null;

	[JsonIgnore]
	IPackageGenerateLoot IDataModelItem.PackageGenerateLoot => null;

	[JsonIgnore]
	public bool IsLimited { get; set; }

	[JsonIgnore]
	public int ItemOrder => 0;

	[JsonIgnore]
	public bool HasHero => false;

	[JsonIgnore]
	public bool HasUnits => false;

	[JsonIgnore]
	public bool HasEquipments => false;

	[ProtoMember(1, Name = "ItemType")]
	[JsonIgnore]
	public int ItemTypeProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "ResourceType")]
	[JsonIgnore]
	public int ResourceTypeProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "ItemID")]
	[JsonIgnore]
	public string ItemIDProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "Amount")]
	public int AmountProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(5, Name = "Equipment")]
	[JsonIgnore]
	public DataModelEquipment EquipmentProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(6, Name = "PackageGenerateLoot")]
	[JsonIgnore]
	public PackageGenerateLoot PackageGenerateLootProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public DataModelItem()
	{
	}

	public void SetAmount(int newAmount)
	{
	}

	public DataModelItem(ConfigEnums.GameItemType itemType, ConfigEnums.ResourceType resourceType, string itemID, int amount)
	{
	}

	public DataModelItem(ConfigEnums.GameItemType itemType, ConfigEnums.ResourceType resourceType, string itemID, int amount, DataModelEquipment equipment, PackageGenerateLoot packageGenerateLoot)
	{
	}

	public DataModelItem(IDataModelItem other)
	{
	}

	public DataModelItem(IDataModelEquipment equipment, int amount)
	{
	}

	public DataModelItem(ILootPackage lootPackage, int count, IEnumerable<IDataModelItem> loot)
	{
	}

	public DataModelItem Clone()
	{
		return null;
	}

	public bool TryMerge(IDataModelItem item)
	{
		return false;
	}

	public bool CanMerge(IDataModelItem item)
	{
		return false;
	}

	private bool CanMergeType(IDataModelItem item)
	{
		return false;
	}
}
