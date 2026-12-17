using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class SubscriptionList : IMessage<SubscriptionList>, IMessage, IEquatable<SubscriptionList>, IDeepCloneable<SubscriptionList>, IBufferMessage, IApiSubscriptionList
{
	private static readonly MessageParser<SubscriptionList> _parser;

	private UnknownFieldSet _unknownFields;

	public const int ValidatedSubscriptionsFieldNumber = 1;

	private static readonly FieldCodec<ValidatedSubscription> _repeated_validatedSubscriptions_codec;

	private readonly RepeatedField<ValidatedSubscription> validatedSubscriptions_;

	public const int CursorFieldNumber = 2;

	private string cursor_;

	public const int PrevCursorFieldNumber = 3;

	private string prevCursor_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SubscriptionList> Parser => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<ValidatedSubscription> ValidatedSubscriptions => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Cursor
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
	public string PrevCursor
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	IEnumerable<IApiValidatedSubscription> IApiSubscriptionList.ValidatedSubscriptions => null;

	private MessageDescriptor pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor()
	{
		return null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public SubscriptionList()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public SubscriptionList(SubscriptionList other)
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public SubscriptionList Clone()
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
	public bool Equals(SubscriptionList other)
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
	public void MergeFrom(SubscriptionList other)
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
