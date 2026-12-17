using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public class DataModelBotsState : DataModelBase, IDataModelBotsState
{
	[JsonProperty("t")]
	public ObscuredLong CalculatedTime { get; internal set; }

	[JsonProperty("p")]
	public ObscuredInt LastScreenOpenedPoints { get; internal set; }

	[JsonProperty("b")]
	public List<DataModelLiveOpsBot> Bots { get; internal set; }

	[JsonIgnore]
	long IDataModelBotsState.CalculatedTime => 0L;

	[JsonIgnore]
	int IDataModelBotsState.LastScreenOpenedPoints => 0;

	[JsonIgnore]
	IReadOnlyList<ILiveOpsEntity> IDataModelBotsState.Bots => null;

	[JsonIgnore]
	[ProtoMember(1, Name = "CalculatedTime")]
	public long CalculatedTimeProto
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
	[ProtoMember(2, Name = "LastScreenOpenedPoints")]
	public int LastScreenOpenedPointsProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "Bots")]
	[JsonIgnore]
	public List<DataModelLiveOpsBot> BotsProto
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
	public DataModelBotsState()
	{
	}
}
