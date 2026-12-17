using System;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelGemMine : DataRootModelBase
{
	[JsonProperty("Level")]
	public ObscuredInt Level;

	[ProtoMember(1, Name = "Level")]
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
}
