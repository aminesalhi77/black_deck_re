using Newtonsoft.Json;
using ProtoBuf;
using UnityEngine;

namespace BlackDeck.Data;

[ProtoContract]
public class DataModelTempleRaidingItem : DataModelBase, IDataModelTempleRaidingItem
{
	[JsonProperty("x")]
	public int X { get; internal set; }

	[JsonProperty("y")]
	public int Y { get; internal set; }

	public Vector2Int Position => default;

	[ProtoMember(1, Name = "X")]
	[JsonIgnore]
	public int XProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "Y")]
	[JsonIgnore]
	public int YProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}
}
