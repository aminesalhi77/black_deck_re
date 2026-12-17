using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelMissions : DataRootModelBase, IDataRootModelMissions
{
	[JsonIgnore]
	[ProtoMember(1, Name = "Missions")]
	public List<DataModelMission> MissionsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "Tiers")]
	[JsonIgnore]
	public IDictionary<int, int> TiersProto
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
	IReadOnlyList<IDataModelMission> IDataRootModelMissions.Missions => null;

	[JsonIgnore]
	IReadOnlyDictionary<DataTypes.MissionType, int> IDataRootModelMissions.Tiers => null;

	[JsonProperty("Missions")]
	public List<DataModelMission> Missions { get; set; }

	[JsonProperty("Tiers")]
	public Dictionary<DataTypes.MissionType, int> Tiers { get; set; }

	IDataModelMission IDataRootModelMissions.GetMission(Func<IDataModelMission, bool> predicate)
	{
		return null;
	}

	IEnumerable<IDataModelMission> IDataRootModelMissions.GetMissions(Func<IDataModelMission, bool> predicate)
	{
		return null;
	}

	[JsonConstructor]
	public DataRootModelMissions()
	{
	}
}
