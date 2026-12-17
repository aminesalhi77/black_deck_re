using System;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public class DataModelCardClass : DataModelBase, IDataModelCardClass
{
	[JsonProperty("ClassId")]
	internal ObscuredInt classId;

	[JsonProperty("Level")]
	internal ObscuredInt level;

	[JsonIgnore]
	public int ClassId => 0;

	[JsonIgnore]
	public int Level => 0;

	[JsonIgnore]
	[ProtoMember(1, Name = "classId")]
	public int classIdProto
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
	[ProtoMember(2, Name = "level")]
	public int levelProto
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
	public DataModelCardClass()
	{
	}

	public DataModelCardClass(int classId, int level)
	{
	}
}
