using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf.Collections;

namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class FeatureSetDefaults : IMessage<FeatureSetDefaults>, IMessage, IEquatable<FeatureSetDefaults>, IDeepCloneable<FeatureSetDefaults>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		[DebuggerDisplay("{ToString(),nq}")]
		public sealed class FeatureSetEditionDefault : IMessage<FeatureSetEditionDefault>, IMessage, IEquatable<FeatureSetEditionDefault>, IDeepCloneable<FeatureSetEditionDefault>, IBufferMessage
		{
			private static readonly MessageParser<FeatureSetEditionDefault> _parser;

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			private static readonly Edition EditionDefaultValue;

			private Edition edition_;

			private FeatureSet overridableFeatures_;

			private FeatureSet fixedFeatures_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<FeatureSetEditionDefault> Parser => null;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => null;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Edition Edition
			{
				get
				{
					return Edition.Unknown;
				}
				set
				{
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasEdition => false;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FeatureSet OverridableFeatures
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
			public FeatureSet FixedFeatures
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FeatureSetEditionDefault()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FeatureSetEditionDefault(FeatureSetEditionDefault other)
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FeatureSetEditionDefault Clone()
			{
				return null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearEdition()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object other)
			{
				return false;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(FeatureSetEditionDefault other)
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
			public void MergeFrom(FeatureSetEditionDefault other)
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

	private static readonly MessageParser<FeatureSetDefaults> _parser;

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	private static readonly FieldCodec<Types.FeatureSetEditionDefault> _repeated_defaults_codec;

	private readonly RepeatedField<Types.FeatureSetEditionDefault> defaults_;

	private static readonly Edition MinimumEditionDefaultValue;

	private Edition minimumEdition_;

	private static readonly Edition MaximumEditionDefaultValue;

	private Edition maximumEdition_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FeatureSetDefaults> Parser => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Types.FeatureSetEditionDefault> Defaults => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Edition MinimumEdition
	{
		get
		{
			return Edition.Unknown;
		}
		set
		{
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool HasMinimumEdition => false;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public Edition MaximumEdition
	{
		get
		{
			return Edition.Unknown;
		}
		set
		{
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool HasMaximumEdition => false;

	private MessageDescriptor pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor()
	{
		return null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FeatureSetDefaults()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FeatureSetDefaults(FeatureSetDefaults other)
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FeatureSetDefaults Clone()
	{
		return null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void ClearMinimumEdition()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void ClearMaximumEdition()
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
	public bool Equals(FeatureSetDefaults other)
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
	public void MergeFrom(FeatureSetDefaults other)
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
