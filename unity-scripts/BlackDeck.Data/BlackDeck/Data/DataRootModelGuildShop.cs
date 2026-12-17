using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelGuildShop : DataRootModelBase, IDataModelGuildShop
{
	[JsonProperty("gsl")]
	internal Dictionary<string, int> limits;

	[JsonProperty("gsts")]
	internal Dictionary<string, long> timerSlots;

	[JsonProperty("gstsa")]
	internal ObscuredInt timerSlotsAlert;

	[JsonProperty("igsa")]
	internal ObscuredBool isAlert;

	[ProtoMember(1, Name = "limits")]
	[JsonIgnore]
	public Dictionary<string, int> limitsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "TimerSlots")]
	[JsonIgnore]
	public Dictionary<string, long> timerSlotsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "TimerSlotsAlert")]
	[JsonIgnore]
	public int timerSlotsAlertProto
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
	[ProtoMember(4, Name = "isAlert")]
	public bool isAlertProto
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
	IReadOnlyDictionary<string, int> IDataModelGuildShop.Limits => null;

	[JsonIgnore]
	IReadOnlyDictionary<string, long> IDataModelGuildShop.TimerSlots => null;

	[JsonIgnore]
	int IDataModelGuildShop.TimerSlotsAlert => 0;

	[JsonIgnore]
	bool IDataModelGuildShop.IsAlert => false;
}
