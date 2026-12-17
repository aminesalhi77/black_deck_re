using System;

namespace Newtonsoft.Json.Bson;

[Obsolete("BSON reading and writing has been moved to its own package. See https://www.nuget.org/packages/Newtonsoft.Json.Bson for more details.")]
public class BsonWriter : JsonWriter
{
	private readonly BsonBinaryWriter _writer;

	private BsonToken _root;

	private BsonToken _parent;

	private string _propertyName;

	public override void Flush()
	{
	}

	private void AddValue(object value, BsonType type)
	{
	}

	internal void AddToken(BsonToken token)
	{
	}

	public void WriteObjectId(byte[] value)
	{
	}

	public void WriteRegex(string pattern, string options)
	{
	}
}
