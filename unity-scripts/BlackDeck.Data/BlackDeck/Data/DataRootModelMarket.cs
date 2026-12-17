using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelMarket : DataRootModelBase, IDataModelMarket
{
	[JsonProperty("RefreshTime")]
	public ObscuredLong RefreshTime;

	[JsonProperty("Slots")]
	public List<DataModelMarketSlot> Slots;

	[JsonProperty("BuyCap")]
	public Dictionary<string, int> BuyCap;

	[JsonProperty("Refreshed")]
	public ObscuredBool Refreshed;

	[ProtoMember(1, Name = "RefreshTime")]
	[JsonIgnore]
	public long RefreshTimeProto
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "Slots")]
	public List<DataModelMarketSlot> SlotsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "BuyCap")]
	[JsonIgnore]
	public Dictionary<string, int> BuyCapProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(4, Name = "Refreshed")]
	[JsonIgnore]
	public bool RefreshedProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[JsonIgnore]
	DateTime IDataModelMarket.GetRefreshTime => default;

	[JsonIgnore]
	IReadOnlyList<IDataModelMarketSlot> IDataModelMarket.Slots => null;

	[JsonIgnore]
	IReadOnlyDictionary<string, int> IDataModelMarket.GetBuyCap => null;

	[JsonIgnore]
	bool IDataModelMarket.Refreshed => false;
}
