using System;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public class DataModelArenaGuildInfo : DataModelBase, IDataModelArenaGuildInfo
{
	[JsonProperty("Id")]
	internal string id;

	[JsonProperty("Name")]
	internal string name;

	[JsonProperty("AvatarUrl")]
	internal string avatarUrl;

	string IDataModelArenaGuildInfo.Id => null;

	string IDataModelArenaGuildInfo.Name => null;

	string IDataModelArenaGuildInfo.AvatarUrl => null;

	[ProtoMember(1, Name = "id")]
	[JsonIgnore]
	public string idProto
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
	[ProtoMember(2, Name = "name")]
	public string nameProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "avatarUrl")]
	[JsonIgnore]
	public string avatarUrlProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}
}
