using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using Google.Protobuf.WellKnownTypes;

namespace Core5;

[Serializable]
[DebuggerDisplay("{ToString(),nq}")]
public sealed class Value : IMessage<Value>, IMessage, IEquatable<Value>, IDeepCloneable<Value>, IBufferMessage
{
	public enum KindOneofCase
	{
		None = 0,
		ValueBool = 1,
		ValueInt = 2,
		ValueDouble = 3,
		ValueString = 4,
		ValueDate = 5,
		ValueEntity = 6,
		ValueList = 7
	}

	private static readonly MessageParser<Value> _parser;

	private UnknownFieldSet _unknownFields;

	public const int ValueBoolFieldNumber = 1;

	public const int ValueIntFieldNumber = 2;

	public const int ValueDoubleFieldNumber = 3;

	public const int ValueStringFieldNumber = 4;

	public const int ValueDateFieldNumber = 5;

	public const int ValueEntityFieldNumber = 6;

	public const int ValueListFieldNumber = 7;

	private object kind_;

	private KindOneofCase kindCase_;

	private int _hashCodeCache;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<Value> Parser => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ValueBool
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasValueBool => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ValueInt
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasValueInt => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double ValueDouble
	{
		get
		{
			return 0.0;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasValueDouble => false;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string ValueString
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasValueString => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Timestamp ValueDate
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Entity ValueEntity
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public List ValueList
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KindOneofCase KindCase => KindOneofCase.None;

	private MessageDescriptor pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor()
	{
		return null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Value()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public Value(Value other)
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public Value Clone()
	{
		return null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearValueBool()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearValueInt()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearValueDouble()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearValueString()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearKind()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Value other)
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		return 0;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream output)
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public void MergeFrom(Value other)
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

	public Value(object value)
	{
	}

	public Value(bool value)
	{
	}

	public Value(int value)
	{
	}

	public Value(uint value)
	{
	}

	public Value(long value)
	{
	}

	public Value(float value)
	{
	}

	public Value(double value)
	{
	}

	public Value(string value)
	{
	}

	public Value(DateTime value)
	{
	}

	public Value(Entity entity)
	{
	}

	public Value(List list)
	{
	}

	public static implicit operator Value(bool value)
	{
		return null;
	}

	public static implicit operator Value(int value)
	{
		return null;
	}

	public static implicit operator Value(uint value)
	{
		return null;
	}

	public static implicit operator Value(long value)
	{
		return null;
	}

	public static implicit operator Value(float value)
	{
		return null;
	}

	public static implicit operator Value(double value)
	{
		return null;
	}

	public static implicit operator Value(string value)
	{
		return null;
	}

	public static implicit operator Value(DateTime value)
	{
		return null;
	}

	public static implicit operator bool(Value value)
	{
		return false;
	}

	public static implicit operator int(Value value)
	{
		return 0;
	}

	public static implicit operator uint(Value value)
	{
		return 0u;
	}

	public static implicit operator long(Value value)
	{
		return 0L;
	}

	public static implicit operator float(Value value)
	{
		return 0f;
	}

	public static implicit operator double(Value value)
	{
		return 0.0;
	}

	public static implicit operator string(Value value)
	{
		return null;
	}

	public static implicit operator DateTime(Value value)
	{
		return default;
	}

	public object ToObject()
	{
		return null;
	}

	public int GetHashCodeWithCache(bool recalculate = false)
	{
		return 0;
	}

	public static Value FromJson(string json)
	{
		return null;
	}

	public string ToJson(bool formated)
	{
		return null;
	}
}
