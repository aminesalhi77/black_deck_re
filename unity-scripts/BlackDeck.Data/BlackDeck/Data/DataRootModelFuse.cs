using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public class DataRootModelFuse : DataRootModelBase, IDataModelFuse
{
	[JsonProperty("ShowedAlerts")]
	public List<string> idShowedAlerts;

	[JsonProperty("FuseLimit")]
	public Dictionary<string, ObscuredInt> FuseLimit;

	[JsonProperty("Fuses")]
	public Dictionary<string, DataModelFuseElement> Fuses;

	[JsonProperty("ActiveFuses")]
	public List<string> ActiveFuses;

	[JsonIgnore]
	[ProtoMember(1, Name = "idShowedAlerts")]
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

	[JsonIgnore]
	[ProtoMember(2, Name = "FuseLimit")]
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

	[JsonIgnore]
	[ProtoMember(3, Name = "Fuses")]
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

	[JsonIgnore]
	[ProtoMember(4, Name = "ActiveFuses")]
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

	[JsonIgnore]
	IReadOnlyList<string> IDataModelFuse.IdShowedAlerts => null;

	[JsonIgnore]
	IReadOnlyList<string> IDataModelFuse.ActiveFuses => null;

	public int GetLimit(string fuseId)
	{
		return 0;
	}

	public string GetSelectedCardId(string fuseId, int slotIndex)
	{
		return null;
	}

	public bool IsCardIdSelected(string fuseId, string cardId)
	{
		return false;
	}

	public bool IsCardsInFuse(string cardId)
	{
		return false;
	}

	public bool IsAlertShowed(string id)
	{
		return false;
	}
}
