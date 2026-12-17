using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using Google.Protobuf.WellKnownTypes;

namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class Tournament : IMessage<Tournament>, IMessage, IEquatable<Tournament>, IDeepCloneable<Tournament>, IBufferMessage
{
	private static readonly MessageParser<Tournament> _parser;

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private string id_;

	public const int TitleFieldNumber = 2;

	private string title_;

	public const int DescriptionFieldNumber = 3;

	private string description_;

	public const int CategoryFieldNumber = 4;

	private uint category_;

	public const int SortOrderFieldNumber = 5;

	private uint sortOrder_;

	public const int SizeFieldNumber = 6;

	private uint size_;

	public const int MaxSizeFieldNumber = 7;

	private uint maxSize_;

	public const int MaxNumScoreFieldNumber = 8;

	private uint maxNumScore_;

	public const int CanEnterFieldNumber = 9;

	private bool canEnter_;

	public const int EndActiveFieldNumber = 10;

	private uint endActive_;

	public const int NextResetFieldNumber = 11;

	private uint nextReset_;

	public const int MetadataFieldNumber = 12;

	private string metadata_;

	public const int CreateTimeFieldNumber = 13;

	private Timestamp createTime_;

	public const int StartTimeFieldNumber = 14;

	private Timestamp startTime_;

	public const int EndTimeFieldNumber = 15;

	private Timestamp endTime_;

	public const int DurationFieldNumber = 16;

	private uint duration_;

	public const int StartActiveFieldNumber = 17;

	private uint startActive_;

	public const int PrevResetFieldNumber = 18;

	private uint prevReset_;

	public const int OperatorFieldNumber = 19;

	private Operator operator_;

	public const int AuthoritativeFieldNumber = 20;

	private bool authoritative_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Tournament> Parser => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Id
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
	public string Title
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
	public string Description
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
	public uint Category
	{
		get
		{
			return 0u;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint SortOrder
	{
		get
		{
			return 0u;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Size
	{
		get
		{
			return 0u;
		}
		set
		{
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MaxSize
	{
		get
		{
			return 0u;
		}
		set
		{
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MaxNumScore
	{
		get
		{
			return 0u;
		}
		set
		{
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool CanEnter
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
	public uint EndActive
	{
		get
		{
			return 0u;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NextReset
	{
		get
		{
			return 0u;
		}
		set
		{
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public Timestamp CreateTime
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
	public Timestamp StartTime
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
	public Timestamp EndTime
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
	public uint Duration
	{
		get
		{
			return 0u;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint StartActive
	{
		get
		{
			return 0u;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PrevReset
	{
		get
		{
			return 0u;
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Authoritative
	{
		get
		{
			return false;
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
	public Tournament()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Tournament(Tournament other)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Tournament Clone()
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
	public bool Equals(Tournament other)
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(Tournament other)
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
