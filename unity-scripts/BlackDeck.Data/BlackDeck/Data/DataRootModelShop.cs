using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelShop : DataRootModelBase
{
	[JsonProperty("Packs")]
	public List<DataModelShopPack> Packs;

	[ProtoMember(1, Name = "Packs")]
	[JsonIgnore]
	public List<DataModelShopPack> PacksProto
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
