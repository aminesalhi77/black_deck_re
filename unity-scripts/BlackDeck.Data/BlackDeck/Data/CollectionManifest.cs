using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

public sealed class CollectionManifest
{
	[Serializable]
	[ProtoContract]
	public sealed class ManifestData
	{
		[JsonProperty]
		[ProtoMember(1)]
		public Dictionary<string, ulong> Table { get; }
	}

	public const string MANIFEST_ID = "Manifest";

	private static readonly DataCollectionSerializer<ManifestData> ManifestSerializer;

	private Collection _collection;

	private ManifestData _data;

	public static Version THRESHHOLD_VERSION => null;

	public IDictionary<string, ulong> Table => null;

	public CollectionManifest(Collection? collection = null)
	{
	}

	public Collection GetCollection()
	{
		return null;
	}
}
