using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf.Reflection;

namespace Google.Protobuf.WellKnownTypes;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class Timestamp : IMessage<Timestamp>, IMessage, IEquatable<Timestamp>, IDeepCloneable<Timestamp>, IBufferMessage, ICustomDiagnosticMessage, IComparable<Timestamp>
{
	private static readonly MessageParser<Timestamp> _parser;

	private UnknownFieldSet _unknownFields;

	private long seconds_;

	private int nanos_;

	private static readonly DateTime UnixEpoch;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Timestamp> Parser => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long Seconds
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
	public int Nanos
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private MessageDescriptor pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor()
	{
		return null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public Timestamp()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public Timestamp(Timestamp other)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Timestamp Clone()
	{
		return null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return false;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(Timestamp other)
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
	public void MergeFrom(Timestamp other)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
	}

	private static bool IsNormalized(long seconds, int nanoseconds)
	{
		return false;
	}

	public static Duration operator -(Timestamp lhs, Timestamp rhs)
	{
		return null;
	}

	public static Timestamp operator +(Timestamp lhs, Duration rhs)
	{
		return null;
	}

	public static Timestamp operator -(Timestamp lhs, Duration rhs)
	{
		return null;
	}

	public DateTime ToDateTime()
	{
		return default;
	}

	public DateTimeOffset ToDateTimeOffset()
	{
		return default;
	}

	public static Timestamp FromDateTime(DateTime dateTime)
	{
		return null;
	}

	public static Timestamp FromDateTimeOffset(DateTimeOffset dateTimeOffset)
	{
		return null;
	}

	internal static Timestamp Normalize(long seconds, int nanoseconds)
	{
		return null;
	}

	internal static string ToJson(long seconds, int nanoseconds, bool diagnosticOnly)
	{
		return null;
	}

	public int CompareTo(Timestamp other)
	{
		return 0;
	}

	public static bool operator <(Timestamp a, Timestamp b)
	{
		return false;
	}

	public static bool operator >(Timestamp a, Timestamp b)
	{
		return false;
	}

	public static bool operator <=(Timestamp a, Timestamp b)
	{
		return false;
	}

	public static bool operator >=(Timestamp a, Timestamp b)
	{
		return false;
	}

	public static bool operator ==(Timestamp a, Timestamp b)
	{
		return false;
	}

	public static bool operator !=(Timestamp a, Timestamp b)
	{
		return false;
	}

	public string ToDiagnosticString()
	{
		return null;
	}
}
