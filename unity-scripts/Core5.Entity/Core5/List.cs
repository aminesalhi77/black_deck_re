using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Core5;

[Serializable]
[DebuggerDisplay("{ToString(),nq}")]
public sealed class List : IMessage<List>, IMessage, IEquatable<List>, IDeepCloneable<List>, IBufferMessage, IList<object>, ICollection<object>, IEnumerable<object>, IEnumerable, IReadOnlyList<object>, IReadOnlyCollection<object>
{
	private static readonly MessageParser<List> _parser;

	private UnknownFieldSet _unknownFields;

	public const int ItemsFieldNumber = 1;

	private static readonly FieldCodec<Value> _repeated_items_codec;

	private readonly RepeatedField<Value> items_;

	private int _hashCodeCache;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<List> Parser => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<Value> Items => null;

	public int Count => 0;

	public bool IsReadOnly => false;

	public object this[int index]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	private MessageDescriptor pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor()
	{
		return null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public List()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public List(List other)
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public List Clone()
	{
		return null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(List other)
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		return 0;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(List other)
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
	}

	public List(Array array)
	{
	}

	public List(ICollection<Value> collection)
	{
	}

	public IEnumerator<object> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public void Add(object item)
	{
	}

	public void Clear()
	{
	}

	public bool Contains(object item)
	{
		return false;
	}

	public void CopyTo(object[] array, int arrayIndex)
	{
	}

	public bool Remove(object item)
	{
		return false;
	}

	public int IndexOf(object item)
	{
		return 0;
	}

	public void Insert(int index, object item)
	{
	}

	public void RemoveAt(int index)
	{
	}

	public int GetHashCodeWithCache(bool recalculate = false)
	{
		return 0;
	}

	public IEnumerable<T> SelectValue<T>(Func<object, T> selector) where T : notnull
	{
		return null;
	}

	public static List FromJson(string json)
	{
		return null;
	}

	public string ToJson(bool formated)
	{
		return null;
	}
}
