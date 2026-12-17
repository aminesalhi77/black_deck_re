using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ListLeaderboardRecordsAroundOwnerRequest : IMessage<ListLeaderboardRecordsAroundOwnerRequest>, IMessage, IEquatable<ListLeaderboardRecordsAroundOwnerRequest>, IDeepCloneable<ListLeaderboardRecordsAroundOwnerRequest>, IBufferMessage
{
	private static readonly MessageParser<ListLeaderboardRecordsAroundOwnerRequest> _parser;

	private UnknownFieldSet _unknownFields;

	public const int LeaderboardIdFieldNumber = 1;

	private string leaderboardId_;

	public const int LimitFieldNumber = 2;

	private static readonly FieldCodec<uint?> _single_limit_codec;

	private uint? limit_;

	public const int OwnerIdFieldNumber = 3;

	private string ownerId_;

	public const int ExpiryFieldNumber = 4;

	private static readonly FieldCodec<long?> _single_expiry_codec;

	private long? expiry_;

	public const int CursorFieldNumber = 5;

	private string cursor_;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<ListLeaderboardRecordsAroundOwnerRequest> Parser => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string LeaderboardId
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
	public uint? Limit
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
	public string OwnerId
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
	public long? Expiry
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

	private MessageDescriptor pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor()
	{
		return null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ListLeaderboardRecordsAroundOwnerRequest()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ListLeaderboardRecordsAroundOwnerRequest(ListLeaderboardRecordsAroundOwnerRequest other)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ListLeaderboardRecordsAroundOwnerRequest Clone()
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
	public bool Equals(ListLeaderboardRecordsAroundOwnerRequest other)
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
	public void MergeFrom(ListLeaderboardRecordsAroundOwnerRequest other)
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
