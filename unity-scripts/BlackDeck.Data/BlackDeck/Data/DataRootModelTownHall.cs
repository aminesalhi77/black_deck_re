using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelTownHall : DataRootModelBase
{
	[JsonProperty("FractionsLevel")]
	public Dictionary<ConfigEnums.FractionType, ObscuredInt> FractionsLevel;

	[JsonIgnore]
	[ProtoMember(1, Name = "FractionsLevel")]
	public IDictionary<int, int> FractionsLevelProto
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
