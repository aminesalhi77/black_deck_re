using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelMarketBefore : DataModelBase
{
	[JsonProperty("RefreshTime")]
	public ObscuredLong RefreshTime;

	[JsonProperty("Slots")]
	public List<DataModelMarketSlot> Slots;

	[JsonProperty("BuyCap")]
	public Dictionary<string, int> BuyCap;

	[JsonProperty("Refreshed")]
	public ObscuredBool Refreshed;

	[JsonIgnore]
	[ProtoMember(1, Name = "RefreshTime")]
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

	[ProtoMember(2, Name = "Slots")]
	[JsonIgnore]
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

	[JsonIgnore]
	[ProtoMember(3, Name = "BuyCap")]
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

	[JsonIgnore]
	[ProtoMember(4, Name = "Refreshed")]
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
}
