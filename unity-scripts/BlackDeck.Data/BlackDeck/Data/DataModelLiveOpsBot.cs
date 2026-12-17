using System;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public class DataModelLiveOpsBot : DataModelBase, ILiveOpsEntity
{
	[JsonProperty("id")]
	public string Id { get; internal set; }

	[JsonProperty("n")]
	public string Name { get; internal set; }

	[JsonProperty("a")]
	public string Avatar { get; internal set; }

	[JsonProperty("r")]
	public int Rank { get; internal set; }

	[JsonProperty("p")]
	public int Points { get; internal set; }

	[JsonIgnore]
	string ILiveOpsEntity.Id => null;

	[JsonIgnore]
	string ILiveOpsEntity.Name => null;

	[JsonIgnore]
	string ILiveOpsEntity.Avatar => null;

	[JsonIgnore]
	int ILiveOpsEntity.Score => 0;

	[JsonIgnore]
	int ILiveOpsEntity.Rank => 0;

	[JsonIgnore]
	int ILiveOpsEntity.Position => 0;

	[JsonIgnore]
	bool ILiveOpsEntity.Subscription => false;

	[JsonIgnore]
	long ILiveOpsEntity.UpdateTime => 0L;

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

	[JsonIgnore]
	[ProtoMember(2, Name = "Name")]
	public string NameProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "Avatar")]
	[JsonIgnore]
	public string AvatarProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(4, Name = "Rank")]
	[JsonIgnore]
	public int RankProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(5, Name = "Points")]
	[JsonIgnore]
	public int ScoreProto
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
	public DataModelLiveOpsBot()
	{
	}
}
