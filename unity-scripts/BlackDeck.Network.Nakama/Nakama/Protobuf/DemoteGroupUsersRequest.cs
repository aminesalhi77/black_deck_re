using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class DemoteGroupUsersRequest : IMessage<DemoteGroupUsersRequest>, IMessage, IEquatable<DemoteGroupUsersRequest>, IDeepCloneable<DemoteGroupUsersRequest>, IBufferMessage
{
	private static readonly MessageParser<DemoteGroupUsersRequest> _parser;

	private UnknownFieldSet _unknownFields;

	public const int GroupIdFieldNumber = 1;

	private string groupId_;

	public const int UserIdsFieldNumber = 2;

	private static readonly FieldCodec<string> _repeated_userIds_codec;

	private readonly RepeatedField<string> userIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DemoteGroupUsersRequest> Parser => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string GroupId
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
	public RepeatedField<string> UserIds => null;

	private MessageDescriptor pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor()
	{
		return null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DemoteGroupUsersRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DemoteGroupUsersRequest(DemoteGroupUsersRequest other)
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DemoteGroupUsersRequest Clone()
	{
		return null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DemoteGroupUsersRequest other)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DemoteGroupUsersRequest other)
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
