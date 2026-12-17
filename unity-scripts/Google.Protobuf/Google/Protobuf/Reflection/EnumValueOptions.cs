using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf.Collections;

namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class EnumValueOptions : IExtendableMessage<EnumValueOptions>, IMessage<EnumValueOptions>, IMessage, IEquatable<EnumValueOptions>, IDeepCloneable<EnumValueOptions>, IBufferMessage
{
	private static readonly MessageParser<EnumValueOptions> _parser;

	private UnknownFieldSet _unknownFields;

	internal ExtensionSet<EnumValueOptions> _extensions;

	private int _hasBits0;

	private static readonly bool DeprecatedDefaultValue;

	private bool deprecated_;

	private FeatureSet features_;

	private static readonly bool DebugRedactDefaultValue;

	private bool debugRedact_;

	private FieldOptions.Types.FeatureSupport featureSupport_;

	private static readonly FieldCodec<UninterpretedOption> _repeated_uninterpretedOption_codec;

	private readonly RepeatedField<UninterpretedOption> uninterpretedOption_;

	private ExtensionSet<EnumValueOptions> _Extensions => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EnumValueOptions> Parser => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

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
	public bool DebugRedact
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
	public bool HasDebugRedact => false;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FieldOptions.Types.FeatureSupport FeatureSupport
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EnumValueOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnumValueOptions(EnumValueOptions other)
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EnumValueOptions Clone()
	{
		return null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void ClearDeprecated()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void ClearDebugRedact()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EnumValueOptions other)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EnumValueOptions other)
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

	public TValue GetExtension<TValue>(Extension<EnumValueOptions, TValue> extension)
	{
		return default;
	}

	public RepeatedField<TValue> GetExtension<TValue>(RepeatedExtension<EnumValueOptions, TValue> extension)
	{
		return null;
	}

	public RepeatedField<TValue> GetOrInitializeExtension<TValue>(RepeatedExtension<EnumValueOptions, TValue> extension)
	{
		return null;
	}

	public void SetExtension<TValue>(Extension<EnumValueOptions, TValue> extension, TValue value)
	{
	}

	public bool HasExtension<TValue>(Extension<EnumValueOptions, TValue> extension)
	{
		return false;
	}

	public void ClearExtension<TValue>(Extension<EnumValueOptions, TValue> extension)
	{
	}

	public void ClearExtension<TValue>(RepeatedExtension<EnumValueOptions, TValue> extension)
	{
	}
}
