using System.IO;
using JetBrains.Annotations;
using Newtonsoft.Json;

namespace BlackDeck.Data;

public abstract class DataCollectionSerializer
{
	protected static readonly MemoryStream CachedStream;

	protected static readonly StreamWriter StreamWriter;

	protected static readonly JsonTextWriter JsonTextWriter;

	protected static readonly JsonSerializer JsonSerializer;

	protected static readonly JsonSerializer JsonSerializerNoConveters;

	[PublicAPI]
	public bool IsSupportBinary { get; private set; }

	static DataCollectionSerializer()
	{
	}

	protected DataCollectionSerializer(bool isSupportBinary)
	{
	}

	public abstract string ToJson(object target, bool useConverters);

	public abstract string ToJsonGzip(object target, bool useConverters);

	public abstract byte[] ToBinary(object target);

	public abstract object FromJson(string json, bool useConverters);

	public abstract object FromBinary(byte[] bytes);
}
internal sealed class DataCollectionSerializer<TCollection> : DataCollectionSerializer where TCollection : notnull
{
	[PublicAPI]
	public string CollectionId { get; private set; }

	public DataCollectionSerializer(string collectionId, bool isSupportBinary)
		: base(isSupportBinary: false)
	{
	}

	public override string ToJson(object target, bool useConverters)
	{
		return null;
	}

	public override string ToJsonGzip(object target, bool useConverters)
	{
		return null;
	}

	public override byte[] ToBinary(object target)
	{
		return null;
	}

	public override object FromJson(string json, bool useConverters)
	{
		return null;
	}

	public override object FromBinary(byte[] bytes)
	{
		return null;
	}
}
