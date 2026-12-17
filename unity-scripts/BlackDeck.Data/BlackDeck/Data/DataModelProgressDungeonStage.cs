using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelProgressDungeonStage : DataModelBase, IDataModelProgressDungeonStage
{
	[JsonIgnore]
	int IDataModelProgressDungeonStage.Status => 0;

	[JsonIgnore]
	int IDataModelProgressDungeonStage.Starts => 0;

	[JsonProperty("t")]
	public ObscuredInt Status { get; internal set; }

	[JsonProperty("s")]
	public ObscuredInt Starts { get; internal set; }

	[JsonProperty("w")]
	public List<ObscuredInt> Wins { get; internal set; }

	[ProtoMember(1, Name = "Status")]
	[JsonIgnore]
	public int StatusProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "Starts")]
	[JsonIgnore]
	public int StartsProto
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
	[ProtoMember(3, Name = "Wins")]
	public IList<int> WinsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	int IDataModelProgressDungeonStage.GetWins(int difficult)
	{
		return 0;
	}

	[JsonConstructor]
	public DataModelProgressDungeonStage()
	{
	}

	public DataModelProgressDungeonStage(int status)
	{
	}

	public DataModelProgressDungeonStage(int status, int starts, IEnumerable<ObscuredInt> wins)
	{
	}
}
