using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf.Collections;

namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class FileOptions : IExtendableMessage<FileOptions>, IMessage<FileOptions>, IMessage, IEquatable<FileOptions>, IDeepCloneable<FileOptions>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class Types
	{
		public enum OptimizeMode
		{
			[OriginalName("SPEED")]
			Speed = 1,
			[OriginalName("CODE_SIZE")]
			CodeSize = 2,
			[OriginalName("LITE_RUNTIME")]
			LiteRuntime = 3
		}
	}

	private static readonly MessageParser<FileOptions> _parser;

	private UnknownFieldSet _unknownFields;

	internal ExtensionSet<FileOptions> _extensions;

	private int _hasBits0;

	private static readonly string JavaPackageDefaultValue;

	private string javaPackage_;

	private static readonly string JavaOuterClassnameDefaultValue;

	private string javaOuterClassname_;

	private static readonly bool JavaMultipleFilesDefaultValue;

	private bool javaMultipleFiles_;

	private static readonly bool JavaGenerateEqualsAndHashDefaultValue;

	private bool javaGenerateEqualsAndHash_;

	private static readonly bool JavaStringCheckUtf8DefaultValue;

	private bool javaStringCheckUtf8_;

	private static readonly Types.OptimizeMode OptimizeForDefaultValue;

	private Types.OptimizeMode optimizeFor_;

	private static readonly string GoPackageDefaultValue;

	private string goPackage_;

	private static readonly bool CcGenericServicesDefaultValue;

	private bool ccGenericServices_;

	private static readonly bool JavaGenericServicesDefaultValue;

	private bool javaGenericServices_;

	private static readonly bool PyGenericServicesDefaultValue;

	private bool pyGenericServices_;

	private static readonly bool DeprecatedDefaultValue;

	private bool deprecated_;

	private static readonly bool CcEnableArenasDefaultValue;

	private bool ccEnableArenas_;

	private static readonly string ObjcClassPrefixDefaultValue;

	private string objcClassPrefix_;

	private static readonly string CsharpNamespaceDefaultValue;

	private string csharpNamespace_;

	private static readonly string SwiftPrefixDefaultValue;

	private string swiftPrefix_;

	private static readonly string PhpClassPrefixDefaultValue;

	private string phpClassPrefix_;

	private static readonly string PhpNamespaceDefaultValue;

	private string phpNamespace_;

	private static readonly string PhpMetadataNamespaceDefaultValue;

	private string phpMetadataNamespace_;

	private static readonly string RubyPackageDefaultValue;

	private string rubyPackage_;

	private FeatureSet features_;

	private static readonly FieldCodec<UninterpretedOption> _repeated_uninterpretedOption_codec;

	private readonly RepeatedField<UninterpretedOption> uninterpretedOption_;

	private ExtensionSet<FileOptions> _Extensions => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FileOptions> Parser => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string JavaPackage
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
	public bool HasJavaPackage => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string JavaOuterClassname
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
	public bool HasJavaOuterClassname => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool JavaMultipleFiles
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
	public bool HasJavaMultipleFiles => false;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public bool JavaGenerateEqualsAndHash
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
	public bool HasJavaGenerateEqualsAndHash => false;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool JavaStringCheckUtf8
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
	public bool HasJavaStringCheckUtf8 => false;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public Types.OptimizeMode OptimizeFor
	{
		get
		{
			return (Types.OptimizeMode)0;
		}
		set
		{
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool HasOptimizeFor => false;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string GoPackage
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
	public bool HasGoPackage => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CcGenericServices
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
	public bool HasCcGenericServices => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool JavaGenericServices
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
	public bool HasJavaGenericServices => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool PyGenericServices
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
	public bool HasPyGenericServices => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public bool CcEnableArenas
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
	public bool HasCcEnableArenas => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ObjcClassPrefix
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
	public bool HasObjcClassPrefix => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string CsharpNamespace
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
	public bool HasCsharpNamespace => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string SwiftPrefix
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
	public bool HasSwiftPrefix => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string PhpClassPrefix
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
	public bool HasPhpClassPrefix => false;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string PhpNamespace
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
	public bool HasPhpNamespace => false;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string PhpMetadataNamespace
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
	public bool HasPhpMetadataNamespace => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string RubyPackage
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
	public bool HasRubyPackage => false;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<UninterpretedOption> UninterpretedOption => null;

	private MessageDescriptor pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor()
	{
		return null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FileOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FileOptions(FileOptions other)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FileOptions Clone()
	{
		return null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearJavaPackage()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearJavaOuterClassname()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearJavaMultipleFiles()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public void ClearJavaGenerateEqualsAndHash()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearJavaStringCheckUtf8()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOptimizeFor()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGoPackage()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCcGenericServices()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearJavaGenericServices()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPyGenericServices()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void ClearDeprecated()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCcEnableArenas()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void ClearObjcClassPrefix()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCsharpNamespace()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSwiftPrefix()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPhpClassPrefix()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPhpNamespace()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void ClearPhpMetadataNamespace()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRubyPackage()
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
	public bool Equals(FileOptions other)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FileOptions other)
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

	public TValue GetExtension<TValue>(Extension<FileOptions, TValue> extension)
	{
		return default;
	}

	public RepeatedField<TValue> GetExtension<TValue>(RepeatedExtension<FileOptions, TValue> extension)
	{
		return null;
	}

	public RepeatedField<TValue> GetOrInitializeExtension<TValue>(RepeatedExtension<FileOptions, TValue> extension)
	{
		return null;
	}

	public void SetExtension<TValue>(Extension<FileOptions, TValue> extension, TValue value)
	{
	}

	public bool HasExtension<TValue>(Extension<FileOptions, TValue> extension)
	{
		return false;
	}

	public void ClearExtension<TValue>(Extension<FileOptions, TValue> extension)
	{
	}

	public void ClearExtension<TValue>(RepeatedExtension<FileOptions, TValue> extension)
	{
	}
}
