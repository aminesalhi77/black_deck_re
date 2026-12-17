using System;
using JetBrains.Annotations;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck;

[Serializable]
[ProtoContract]
public sealed class Collection
{
	private string _guid;

	[JsonIgnore]
	[ProtoIgnore]
	private Version? _versionData;

	[ProtoIgnore]
	[JsonIgnore]
	public Version VersionData => null;

	[JsonIgnore]
	[ProtoIgnore]
	public CollectionType Type { get; private set; }

	[JsonIgnore]
	[ProtoIgnore]
	public string? Id { get; private set; }

	[JsonProperty("v")]
	[ProtoMember(1)]
	public string? Version { get; set; }

	[JsonProperty("r")]
	[ProtoMember(2)]
	public ulong Revision { get; set; }

	[JsonProperty("d")]
	[ProtoIgnore]
	public string? Json { get; set; }

	[JsonIgnore]
	[ProtoMember(3)]
	public byte[]? Bytes { get; set; }

	[ProtoIgnore]
	[JsonIgnore]
	public object? Data { get; set; }

	[JsonIgnore]
	[ProtoIgnore]
	public Exception? Exception { get; set; }

	[ProtoIgnore]
	[JsonIgnore]
	[PublicAPI]
	public bool IsValidBinary => false;

	[ProtoIgnore]
	[PublicAPI]
	[JsonIgnore]
	public bool IsValidJson => false;

	[ProtoIgnore]
	[JsonIgnore]
	[PublicAPI]
	public bool IsValidData => false;

	[ProtoIgnore]
	[JsonIgnore]
	[PublicAPI]
	public bool IsValid => false;

	[ProtoIgnore]
	[JsonIgnore]
	[PublicAPI]
	public bool RawJson { get; private set; }

	[ProtoIgnore]
	[JsonIgnore]
	[PublicAPI]
	public bool NeedMigrate => false;

	[PublicAPI]
	public void SetDetails(string collectionId, CollectionType type, bool rawJson = false)
	{
	}

	[PublicAPI]
	public void SetVersion(Version? version)
	{
	}

	[PublicAPI]
	public void SetRevision(ulong revision)
	{
	}

	[PublicAPI]
	public void SetData(ulong revision, object data)
	{
	}

	[PublicAPI]
	public void SetJson(ulong revision, string json, bool rawJson)
	{
	}

	[PublicAPI]
	public void SetBytes(ulong revision, byte[] bytes)
	{
	}

	[PublicAPI]
	public void SetException(Exception? exception)
	{
	}

	[JsonConstructor]
	public Collection()
	{
	}

	public Collection(Collection source, CollectionType type)
	{
	}

	public Collection(string collectionId, Version version, ulong revision, object data)
	{
	}

	public Collection(string collectionId, Version version, ulong revision, string json, bool rawJson)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
