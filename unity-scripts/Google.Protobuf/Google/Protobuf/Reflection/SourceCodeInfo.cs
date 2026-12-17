using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf.Collections;

namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class SourceCodeInfo : IExtendableMessage<SourceCodeInfo>, IMessage<SourceCodeInfo>, IMessage, IEquatable<SourceCodeInfo>, IDeepCloneable<SourceCodeInfo>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		[DebuggerDisplay("{ToString(),nq}")]
		public sealed class Location : IMessage<Location>, IMessage, IEquatable<Location>, IDeepCloneable<Location>, IBufferMessage
		{
			private static readonly MessageParser<Location> _parser;

			private UnknownFieldSet _unknownFields;

			private static readonly FieldCodec<int> _repeated_path_codec;

			private readonly RepeatedField<int> path_;

			private static readonly FieldCodec<int> _repeated_span_codec;

			private readonly RepeatedField<int> span_;

			private static readonly string LeadingCommentsDefaultValue;

			private string leadingComments_;

			private static readonly string TrailingCommentsDefaultValue;

			private string trailingComments_;

			private static readonly FieldCodec<string> _repeated_leadingDetachedComments_codec;

			private readonly RepeatedField<string> leadingDetachedComments_;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<Location> Parser => null;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => null;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<int> Path => null;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<int> Span => null;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public string LeadingComments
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
			public bool HasLeadingComments => false;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public string TrailingComments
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
			public bool HasTrailingComments => false;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<string> LeadingDetachedComments => null;

			private MessageDescriptor pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor()
			{
				return null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Location()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public Location(Location other)
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Location Clone()
			{
				return null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearLeadingComments()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearTrailingComments()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return false;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(Location other)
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
			public void MergeFrom(Location other)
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
	}

	private static readonly MessageParser<SourceCodeInfo> _parser;

	private UnknownFieldSet _unknownFields;

	internal ExtensionSet<SourceCodeInfo> _extensions;

	private static readonly FieldCodec<Types.Location> _repeated_location_codec;

	private readonly RepeatedField<Types.Location> location_;

	private ExtensionSet<SourceCodeInfo> _Extensions => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SourceCodeInfo> Parser => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Types.Location> Location => null;

	private MessageDescriptor pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor()
	{
		return null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SourceCodeInfo()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public SourceCodeInfo(SourceCodeInfo other)
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public SourceCodeInfo Clone()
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
	public bool Equals(SourceCodeInfo other)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(SourceCodeInfo other)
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

	public TValue GetExtension<TValue>(Extension<SourceCodeInfo, TValue> extension)
	{
		return default;
	}

	public RepeatedField<TValue> GetExtension<TValue>(RepeatedExtension<SourceCodeInfo, TValue> extension)
	{
		return null;
	}

	public RepeatedField<TValue> GetOrInitializeExtension<TValue>(RepeatedExtension<SourceCodeInfo, TValue> extension)
	{
		return null;
	}

	public void SetExtension<TValue>(Extension<SourceCodeInfo, TValue> extension, TValue value)
	{
	}

	public bool HasExtension<TValue>(Extension<SourceCodeInfo, TValue> extension)
	{
		return false;
	}

	public void ClearExtension<TValue>(Extension<SourceCodeInfo, TValue> extension)
	{
	}

	public void ClearExtension<TValue>(RepeatedExtension<SourceCodeInfo, TValue> extension)
	{
	}
}
