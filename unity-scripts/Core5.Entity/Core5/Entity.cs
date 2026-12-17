using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Core5;

[Serializable]
[DebuggerDisplay("{ToString(),nq}")]
public sealed class Entity : IDictionary<string, object>, ICollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable, IReadOnlyDictionary<string, object>, IReadOnlyCollection<KeyValuePair<string, object>>, IMessage<Entity>, IMessage, IEquatable<Entity>, IDeepCloneable<Entity>, IBufferMessage
{
	private int _hashCodeCache;

	private static readonly MessageParser<Entity> _parser;

	private UnknownFieldSet _unknownFields;

	public const int ItemsFieldNumber = 1;

	private static readonly MapField<uint, Value>.Codec _map_items_codec;

	private readonly MapField<uint, Value> items_;

	public int Count => 0;

	public bool IsReadOnly => false;

	public ICollection<KeyValuePair<uint, Value>> Collection => null;

	public object this[string keyName]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public object this[uint key]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	IEnumerable<string> IReadOnlyDictionary<string, object>.Keys => null;

	IEnumerable<object> IReadOnlyDictionary<string, object>.Values => null;

	ICollection<string> IDictionary<string, object>.Keys => null;

	ICollection<object> IDictionary<string, object>.Values => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<Entity> Parser => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, Value> Items => null;

	public Entity(IDictionary<string, Value> dictionary)
	{
	}

	public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public void Add(KeyValuePair<string, object> item)
	{
	}

	public void Clear()
	{
	}

	public bool Contains(KeyValuePair<string, object> item)
	{
		return false;
	}

	public void CopyTo(KeyValuePair<string, object>[] array, int arrayIndex)
	{
	}

	public bool Remove(KeyValuePair<string, object> item)
	{
		return false;
	}

	public void Add(string keyName, object obj)
	{
	}

	public bool TryGetValue(uint key, out object obj)
	{
		obj = null;
		return false;
	}

	public bool TryGetValue(string keyName, out object obj)
	{
		obj = null;
		return false;
	}

	public bool Remove(string keyName)
	{
		return false;
	}

	public bool ContainsKey(string keyName)
	{
		return false;
	}

	public bool Contains(Entity entity)
	{
		return false;
	}

	public void UpdateFrom(Entity entity)
	{
	}

	public bool HasField(string fieldName, object fieldValue)
	{
		return false;
	}

	public int GetHashCodeWithCache(bool recalculate = false)
	{
		return 0;
	}

	public static Entity ReadFromStream(Stream stream)
	{
		return null;
	}

	public void WriteToStream(Stream stream)
	{
	}

	public static Entity FromJson(string json)
	{
		return null;
	}

	public string ToJson(bool formated)
	{
		return null;
	}

	private MessageDescriptor pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor()
	{
		return null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public Entity()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Entity(Entity other)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Entity Clone()
	{
		return null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return false;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(Entity other)
	{
		return false;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 0;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream output)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(Entity other)
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
	}
}
