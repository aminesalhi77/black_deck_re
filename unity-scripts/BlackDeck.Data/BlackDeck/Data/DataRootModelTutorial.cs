using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelTutorial : DataRootModelBase
{
	[JsonProperty("Stages")]
	public Dictionary<string, bool> Stages;

	[ProtoMember(1, Name = "Stages")]
	[JsonIgnore]
	public Dictionary<string, bool> StagesProto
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
