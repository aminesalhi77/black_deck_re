using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ValidatePurchaseHuaweiRequest : IMessage<ValidatePurchaseHuaweiRequest>, IMessage, IEquatable<ValidatePurchaseHuaweiRequest>, IDeepCloneable<ValidatePurchaseHuaweiRequest>, IBufferMessage
{
	private static readonly MessageParser<ValidatePurchaseHuaweiRequest> _parser;

	private UnknownFieldSet _unknownFields;

	public const int PurchaseFieldNumber = 1;

	private string purchase_;

	public const int SignatureFieldNumber = 2;

	private string signature_;

	public const int PersistFieldNumber = 3;

	private static readonly FieldCodec<bool?> _single_persist_codec;

	private bool? persist_;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<ValidatePurchaseHuaweiRequest> Parser => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string Purchase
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
	public string Signature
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
	public ValidatePurchaseHuaweiRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ValidatePurchaseHuaweiRequest(ValidatePurchaseHuaweiRequest other)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ValidatePurchaseHuaweiRequest Clone()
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
	public bool Equals(ValidatePurchaseHuaweiRequest other)
	{
		return false;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ValidatePurchaseHuaweiRequest other)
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
}
