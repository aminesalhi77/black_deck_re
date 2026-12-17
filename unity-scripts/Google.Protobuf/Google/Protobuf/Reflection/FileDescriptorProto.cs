using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf.Collections;

namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class FileDescriptorProto : IMessage<FileDescriptorProto>, IMessage, IEquatable<FileDescriptorProto>, IDeepCloneable<FileDescriptorProto>, IBufferMessage
{
	private static readonly MessageParser<FileDescriptorProto> _parser;

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	private static readonly string NameDefaultValue;

	private string name_;

	private static readonly string PackageDefaultValue;

	private string package_;

	private static readonly FieldCodec<string> _repeated_dependency_codec;

	private readonly RepeatedField<string> dependency_;

	private static readonly FieldCodec<int> _repeated_publicDependency_codec;

	private readonly RepeatedField<int> publicDependency_;

	private static readonly FieldCodec<int> _repeated_weakDependency_codec;

	private readonly RepeatedField<int> weakDependency_;

	private static readonly FieldCodec<string> _repeated_optionDependency_codec;

	private readonly RepeatedField<string> optionDependency_;

	private static readonly FieldCodec<DescriptorProto> _repeated_messageType_codec;

	private readonly RepeatedField<DescriptorProto> messageType_;

	private static readonly FieldCodec<EnumDescriptorProto> _repeated_enumType_codec;

	private readonly RepeatedField<EnumDescriptorProto> enumType_;

	private static readonly FieldCodec<ServiceDescriptorProto> _repeated_service_codec;

	private readonly RepeatedField<ServiceDescriptorProto> service_;

	private static readonly FieldCodec<FieldDescriptorProto> _repeated_extension_codec;

	private readonly RepeatedField<FieldDescriptorProto> extension_;

	private FileOptions options_;

	private SourceCodeInfo sourceCodeInfo_;

	private static readonly string SyntaxDefaultValue;

	private string syntax_;

	private static readonly Edition EditionDefaultValue;

	private Edition edition_;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FileDescriptorProto> Parser => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Name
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
	public bool HasName => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Package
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
	public bool HasPackage => false;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<string> Dependency => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<int> PublicDependency => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<int> WeakDependency => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> OptionDependency => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<DescriptorProto> MessageType => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<EnumDescriptorProto> EnumType => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ServiceDescriptorProto> Service => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FieldDescriptorProto> Extension => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FileOptions Options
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
	public SourceCodeInfo SourceCodeInfo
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
	public string Syntax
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
	public bool HasSyntax => false;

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

	private MessageDescriptor pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor()
	{
		return null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FileDescriptorProto()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FileDescriptorProto(FileDescriptorProto other)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FileDescriptorProto Clone()
	{
		return null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearName()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPackage()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSyntax()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void ClearEdition()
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
	public bool Equals(FileDescriptorProto other)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(FileDescriptorProto other)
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
