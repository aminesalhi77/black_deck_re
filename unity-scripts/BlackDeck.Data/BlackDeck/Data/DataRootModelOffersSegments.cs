using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelOffersSegments : DataRootModelBase, IDataModelOffersSegments
{
	[JsonProperty("Segments")]
	public List<string> Segments;

	[JsonIgnore]
	[ProtoMember(1, Name = "Segments")]
	public List<string> SegmentsProto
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
	IReadOnlyCollection<string> IDataModelOffersSegments.Segments => null;
}
