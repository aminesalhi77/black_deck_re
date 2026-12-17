using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public class DataModelFuseBefore : DataModelBase
{
	[JsonProperty("ShowedAlerts")]
	public List<string> idShowedAlerts;

	[JsonProperty("FuseLimit")]
	public Dictionary<string, ObscuredInt> FuseLimit;

	[JsonProperty("Fuses")]
	public Dictionary<string, DataModelFuseElement> Fuses;

	[JsonProperty("ActiveFuses")]
	public List<string> ActiveFuses;

	[ProtoMember(1, Name = "idShowedAlerts")]
	[JsonIgnore]
	public List<string> idShowedAlertsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "FuseLimit")]
	[JsonIgnore]
	public IDictionary<string, int> FuseLimitProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "Fuses")]
	[JsonIgnore]
	public IDictionary<string, DataModelFuseElement> FusesProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(4, Name = "ActiveFuses")]
	[JsonIgnore]
	public List<string> ActiveFusesProto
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
