using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelProgressDungeon : DataModelBase, IDataModelProgressDungeon
{
	DateTime IDataModelProgressDungeon.Start => default;

	DateTime IDataModelProgressDungeon.End => default;

	IReadOnlyList<IDataModelProgressDungeonStage> IDataModelProgressDungeon.Stages => null;

	[JsonProperty("s")]
	public ObscuredLong Start { get; internal set; }

	[JsonProperty("e")]
	public ObscuredLong End { get; internal set; }

	[JsonProperty("so")]
	public ObscuredLong StartOverride { get; internal set; }

	[JsonProperty("eo")]
	public ObscuredLong EndOverride { get; internal set; }

	[JsonProperty("l")]
	public List<DataModelProgressDungeonStage> Stages { get; internal set; }

	[ProtoMember(1, Name = "Start")]
	[JsonIgnore]
	public long StartProto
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
	[ProtoMember(2, Name = "End")]
	public long EndProto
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
	[ProtoMember(3, Name = "StartOverride")]
	public long StartOverrideProto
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
	[ProtoMember(4, Name = "EndOverride")]
	public long EndOverrideProto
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
	[ProtoMember(5, Name = "Stages")]
	public List<DataModelProgressDungeonStage> StagesProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public DataModelProgressDungeon()
	{
	}

	public DataModelProgressDungeon(DateTime start, DateTime end)
	{
	}

	public DataModelProgressDungeon(long start, long end, long startOverride, long endOverride, IEnumerable<DataModelProgressDungeonStage> stages)
	{
	}

	private DateTime GetStartTime()
	{
		return default;
	}

	private DateTime GetEndTime()
	{
		return default;
	}
}
