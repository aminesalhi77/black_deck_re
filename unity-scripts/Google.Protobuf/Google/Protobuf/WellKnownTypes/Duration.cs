using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Text;
using Google.Protobuf.Reflection;

namespace Google.Protobuf.WellKnownTypes;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class Duration : IMessage<Duration>, IMessage, IEquatable<Duration>, IDeepCloneable<Duration>, IBufferMessage, ICustomDiagnosticMessage, IComparable<Duration>
{
	private static readonly MessageParser<Duration> _parser;

	private UnknownFieldSet _unknownFields;

	private long seconds_;

	private int nanos_;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<Duration> Parser => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public Duration()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public Duration(Duration other)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Duration Clone()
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
	public bool Equals(Duration other)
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(Duration other)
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

	internal static bool IsNormalized(long seconds, int nanoseconds)
	{
		return false;
	}

	public TimeSpan ToTimeSpan()
	{
		return default;
	}

	public static Duration FromTimeSpan(TimeSpan timeSpan)
	{
		return null;
	}

	public static Duration operator -(Duration value)
	{
		return null;
	}

	public static Duration operator +(Duration lhs, Duration rhs)
	{
		return null;
	}

	public static Duration operator -(Duration lhs, Duration rhs)
	{
		return null;
	}

	internal static Duration Normalize(long seconds, int nanoseconds)
	{
		return null;
	}

	internal static string ToJson(long seconds, int nanoseconds, bool diagnosticOnly)
	{
		return null;
	}

	public string ToDiagnosticString()
	{
		return null;
	}

	internal static void AppendNanoseconds(StringBuilder builder, int nanos)
	{
	}

	public int CompareTo(Duration other)
	{
		return 0;
	}
}
