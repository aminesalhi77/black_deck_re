using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class WriteTournamentRecordRequest : IMessage<WriteTournamentRecordRequest>, IMessage, IEquatable<WriteTournamentRecordRequest>, IDeepCloneable<WriteTournamentRecordRequest>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class Types
	{
		[DebuggerDisplay("{ToString(),nq}")]
		public sealed class TournamentRecordWrite : IMessage<TournamentRecordWrite>, IMessage, IEquatable<TournamentRecordWrite>, IDeepCloneable<TournamentRecordWrite>, IBufferMessage
		{
			private static readonly MessageParser<TournamentRecordWrite> _parser;

			private UnknownFieldSet _unknownFields;

			public const int ScoreFieldNumber = 1;

			private long score_;

			public const int SubscoreFieldNumber = 2;

			private long subscore_;

			public const int MetadataFieldNumber = 3;

			private string metadata_;

			public const int OperatorFieldNumber = 4;

			private Operator operator_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<TournamentRecordWrite> Parser => null;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => null;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long Score
			{
				get
				{
					return 0L;
				}
				set
				{
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public long Subscore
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
			public string Metadata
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
			public Operator Operator
			{
				get
				{
					return Operator.NoOverride;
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
			public TournamentRecordWrite()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public TournamentRecordWrite(TournamentRecordWrite other)
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public TournamentRecordWrite Clone()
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
			public bool Equals(TournamentRecordWrite other)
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
			public void MergeFrom(TournamentRecordWrite other)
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
		}
	}

	private static readonly MessageParser<WriteTournamentRecordRequest> _parser;

	private UnknownFieldSet _unknownFields;

	public const int TournamentIdFieldNumber = 1;

	private string tournamentId_;

	public const int RecordFieldNumber = 2;

	private Types.TournamentRecordWrite record_;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<WriteTournamentRecordRequest> Parser => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string TournamentId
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
	public Types.TournamentRecordWrite Record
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
	public WriteTournamentRecordRequest()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public WriteTournamentRecordRequest(WriteTournamentRecordRequest other)
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public WriteTournamentRecordRequest Clone()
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
	public bool Equals(WriteTournamentRecordRequest other)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(WriteTournamentRecordRequest other)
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
