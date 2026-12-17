using System;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelMarketLootItem : DataModelBase, IDataModelMarketLootItem
{
	[JsonProperty("Item")]
	public DataModelItem Item;

	[JsonProperty("Id")]
	public string Id;

	[JsonProperty("Price")]
	public int Price;

	[JsonProperty("IsPurchase")]
	public ObscuredBool IsPurchase;

	[JsonIgnore]
	string IDataModelMarketLootItem.Id => null;

	[JsonIgnore]
	IDataModelItem IDataModelMarketLootItem.Item => null;

	[JsonIgnore]
	int IDataModelMarketLootItem.Price => 0;

	[JsonIgnore]
	bool IDataModelMarketLootItem.IsPurchase => false;

	[ProtoMember(1, Name = "Item")]
	[JsonIgnore]
	public DataModelItem ItemProto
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
	[ProtoMember(2, Name = "Id")]
	public string IdProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "Price")]
	[JsonIgnore]
	public int PriceProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "IsPurchase")]
	public bool IsPurchaseProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[JsonConstructor]
	public DataModelMarketLootItem()
	{
	}

	public DataModelMarketLootItem(string id, int price)
	{
	}
}
