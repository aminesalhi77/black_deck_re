using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelIndexEquipmentLevelUpLevel : DataModelBase
{
	[JsonProperty("v")]
	public List<ObscuredInt> values;

	[JsonIgnore]
	[ProtoMember(1, Name = "values")]
	public IList<int> valuesProto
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
