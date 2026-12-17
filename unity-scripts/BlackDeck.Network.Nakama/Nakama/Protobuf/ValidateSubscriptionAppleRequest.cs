using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ValidateSubscriptionAppleRequest : IMessage<ValidateSubscriptionAppleRequest>, IMessage, IEquatable<ValidateSubscriptionAppleRequest>, IDeepCloneable<ValidateSubscriptionAppleRequest>, IBufferMessage
{
	private static readonly MessageParser<ValidateSubscriptionAppleRequest> _parser;

	private UnknownFieldSet _unknownFields;

	public const int ReceiptFieldNumber = 1;

	private string receipt_;

	public const int PersistFieldNumber = 2;

	private static readonly FieldCodec<bool?> _single_persist_codec;

	private bool? persist_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ValidateSubscriptionAppleRequest> Parser => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Receipt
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
	public bool? Persist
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ValidateSubscriptionAppleRequest()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ValidateSubscriptionAppleRequest(ValidateSubscriptionAppleRequest other)
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ValidateSubscriptionAppleRequest Clone()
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
	public bool Equals(ValidateSubscriptionAppleRequest other)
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ValidateSubscriptionAppleRequest other)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
	}
}
