using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class TournamentRecordList : IMessage<TournamentRecordList>, IMessage, IEquatable<TournamentRecordList>, IDeepCloneable<TournamentRecordList>, IBufferMessage
{
	private static readonly MessageParser<TournamentRecordList> _parser;

	private UnknownFieldSet _unknownFields;

	public const int RecordsFieldNumber = 1;

	private static readonly FieldCodec<LeaderboardRecord> _repeated_records_codec;

	private readonly RepeatedField<LeaderboardRecord> records_;

	public const int OwnerRecordsFieldNumber = 2;

	private static readonly FieldCodec<LeaderboardRecord> _repeated_ownerRecords_codec;

	private readonly RepeatedField<LeaderboardRecord> ownerRecords_;

	public const int NextCursorFieldNumber = 3;

	private string nextCursor_;

	public const int PrevCursorFieldNumber = 4;

	private string prevCursor_;

	public const int RankCountFieldNumber = 5;

	private long rankCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TournamentRecordList> Parser => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<LeaderboardRecord> Records => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<LeaderboardRecord> OwnerRecords => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string NextCursor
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long RankCount
	{
		get
		{
			return 0L;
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
	public TournamentRecordList()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TournamentRecordList(TournamentRecordList other)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TournamentRecordList Clone()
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
	public bool Equals(TournamentRecordList other)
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
	public void MergeFrom(TournamentRecordList other)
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
