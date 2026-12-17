using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf.Collections;

namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class MessageOptions : IExtendableMessage<MessageOptions>, IMessage<MessageOptions>, IMessage, IEquatable<MessageOptions>, IDeepCloneable<MessageOptions>, IBufferMessage
{
	private static readonly MessageParser<MessageOptions> _parser;

	private UnknownFieldSet _unknownFields;

	internal ExtensionSet<MessageOptions> _extensions;

	private int _hasBits0;

	private static readonly bool MessageSetWireFormatDefaultValue;

	private bool messageSetWireFormat_;

	private static readonly bool NoStandardDescriptorAccessorDefaultValue;

	private bool noStandardDescriptorAccessor_;

	private static readonly bool DeprecatedDefaultValue;

	private bool deprecated_;

	private static readonly bool MapEntryDefaultValue;

	private bool mapEntry_;

	private static readonly bool DeprecatedLegacyJsonFieldConflictsDefaultValue;

	private bool deprecatedLegacyJsonFieldConflicts_;

	private FeatureSet features_;

	private static readonly FieldCodec<UninterpretedOption> _repeated_uninterpretedOption_codec;

	private readonly RepeatedField<UninterpretedOption> uninterpretedOption_;

	private ExtensionSet<MessageOptions> _Extensions => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<MessageOptions> Parser => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool MessageSetWireFormat
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool HasMessageSetWireFormat => false;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool NoStandardDescriptorAccessor
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool HasNoStandardDescriptorAccessor => false;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Deprecated
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool HasDeprecated => false;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool MapEntry
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool HasMapEntry => false;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool DeprecatedLegacyJsonFieldConflicts
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeprecatedLegacyJsonFieldConflicts => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FeatureSet Features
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
	public RepeatedField<UninterpretedOption> UninterpretedOption => null;

	private MessageDescriptor pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor()
	{
		return null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MessageOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MessageOptions(MessageOptions other)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MessageOptions Clone()
	{
		return null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMessageSetWireFormat()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNoStandardDescriptorAccessor()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecated()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void ClearMapEntry()
	{
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecatedLegacyJsonFieldConflicts()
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
	public bool Equals(MessageOptions other)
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
	public void MergeFrom(MessageOptions other)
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

	public TValue GetExtension<TValue>(Extension<MessageOptions, TValue> extension)
	{
		return default;
	}

	public RepeatedField<TValue> GetExtension<TValue>(RepeatedExtension<MessageOptions, TValue> extension)
	{
		return null;
	}

	public RepeatedField<TValue> GetOrInitializeExtension<TValue>(RepeatedExtension<MessageOptions, TValue> extension)
	{
		return null;
	}

	public void SetExtension<TValue>(Extension<MessageOptions, TValue> extension, TValue value)
	{
	}

	public bool HasExtension<TValue>(Extension<MessageOptions, TValue> extension)
	{
		return false;
	}

	public void ClearExtension<TValue>(Extension<MessageOptions, TValue> extension)
	{
	}

	public void ClearExtension<TValue>(RepeatedExtension<MessageOptions, TValue> extension)
	{
	}
}
