using System;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelMarketSlot : DataModelBase, IDataModelMarketSlot
{
	[JsonProperty("IsLock")]
	public ObscuredBool IsLock;

	[JsonProperty("LootItem")]
	public DataModelMarketLootItem LootItem;

	bool IDataModelMarketSlot.IsLock => false;

	IDataModelMarketLootItem IDataModelMarketSlot.Item => null;

	[JsonIgnore]
	[ProtoMember(1, Name = "IsLock")]
	public bool IsLockProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "LootItem")]
	[JsonIgnore]
	public DataModelMarketLootItem LootItemProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[JsonConstructor]
	public DataModelMarketSlot()
	{
	}

	public DataModelMarketSlot(bool isLock, DataModelMarketLootItem item)
	{
	}
}
