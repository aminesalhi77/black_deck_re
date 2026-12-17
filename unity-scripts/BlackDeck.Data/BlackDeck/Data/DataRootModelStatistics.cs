using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelStatistics : DataRootModelBase
{
	[JsonProperty("Statistics")]
	public Dictionary<string, ObscuredInt> Statistics;

	[JsonProperty("ActiveDays")]
	public Dictionary<int, ObscuredLong> ActiveDays;

	[JsonProperty("PurchasesCount")]
	public ObscuredInt PurchasesCount;

	[JsonProperty("EventToTimeMap")]
	public Dictionary<string, ObscuredLong> EventToTimeMap;

	[ProtoMember(1, Name = "Statistics")]
	[JsonIgnore]
	public IDictionary<string, int> StatisticsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "ActiveDays")]
	[JsonIgnore]
	public IDictionary<int, long> ActiveDaysProto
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
	[ProtoMember(3, Name = "PurchasesCount")]
	public int PurchasesCountProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(4, Name = "EventToTimeMap")]
	[JsonIgnore]
	public IDictionary<string, long> EventToTimeMapProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}
}
