using System;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelTrait : DataModelBase, IDataModelTrait
{
	[JsonProperty("CardId")]
	internal ObscuredString cardId;

	[JsonProperty("Level")]
	internal ObscuredInt level;

	[JsonIgnore]
	public string CardId => null;

	[JsonIgnore]
	public int Level => 0;

	[JsonIgnore]
	[ProtoMember(1, Name = "CardId")]
	public string CardIdProto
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
	[ProtoMember(2, Name = "Level")]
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

	[JsonConstructor]
	public DataModelTrait()
	{
	}

	public DataModelTrait(string cardId)
	{
	}

	public DataModelTrait(string cardId, int level)
	{
	}
}
