using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelTempleRaiding : DataModelBase, IDataModelTempleRaiding
{
	[JsonProperty("id")]
	public string Id { get; internal set; }

	[JsonProperty("level")]
	public int Level { get; internal set; }

	[JsonProperty("field")]
	public List<bool> Field { get; internal set; }

	[JsonProperty("items")]
	public List<DataModelTempleRaidingItem> Items { get; internal set; }

	[JsonProperty("closed_tiles")]
	public int ClosedTilesCounter { get; internal set; }

	[JsonProperty("empty_tiles")]
	public int EmptyTilesCounter { get; internal set; }

	[JsonProperty("stones_tiles")]
	public int StoneTilesCounter { get; internal set; }

	[JsonProperty("reward_tiles")]
	public int RewardTilesCounter { get; internal set; }

	IReadOnlyCollection<bool> IDataModelTempleRaiding.Field => null;

	IReadOnlyList<IDataModelTempleRaidingItem> IDataModelTempleRaiding.Items => null;

	[JsonIgnore]
	[ProtoMember(1, Name = "Id")]
	public string IdProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "Level")]
	[JsonIgnore]
	public int LevelProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "Field")]
	[JsonIgnore]
	public List<bool> FieldProto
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
	[ProtoMember(4, Name = "Items")]
	public List<DataModelTempleRaidingItem> ItemsProto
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
	[ProtoMember(5, Name = "EmptyTilesCounter")]
	public int EmptyTilesCounterProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(6, Name = "ClosedTilesCounter")]
	[JsonIgnore]
	public int ClosedTilesCounterProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(7, Name = "StoneTilesCounter")]
	[JsonIgnore]
	public int StoneTilesCounterProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(8, Name = "RewardTilesCounter")]
	[JsonIgnore]
	public int RewardTilesCounterProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[JsonConstructor]
	public DataModelTempleRaiding()
	{
	}
}
