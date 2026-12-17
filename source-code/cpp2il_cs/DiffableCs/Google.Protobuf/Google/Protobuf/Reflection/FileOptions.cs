namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class FileOptions : IExtendableMessage<FileOptions>, IMessage<FileOptions>, IMessage, IEquatable<FileOptions>, IDeepCloneable<FileOptions>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal FileOptions <.cctor>b__215_0() { }

	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	internal static class Types
	{
		internal enum OptimizeMode
		{
			Speed = 1,
			CodeSize = 2,
			LiteRuntime = 3,
		}


	}

	private static readonly MessageParser<FileOptions> _parser; //Field offset: 0x0
	private static readonly string JavaPackageDefaultValue; //Field offset: 0x8
	private static readonly string JavaOuterClassnameDefaultValue; //Field offset: 0x10
	private static readonly bool JavaMultipleFilesDefaultValue; //Field offset: 0x18
	private static readonly bool JavaGenerateEqualsAndHashDefaultValue; //Field offset: 0x19
	private static readonly bool JavaStringCheckUtf8DefaultValue; //Field offset: 0x1A
	private static readonly OptimizeMode OptimizeForDefaultValue; //Field offset: 0x1C
	private static readonly string GoPackageDefaultValue; //Field offset: 0x20
	private static readonly bool CcGenericServicesDefaultValue; //Field offset: 0x28
	private static readonly bool JavaGenericServicesDefaultValue; //Field offset: 0x29
	private static readonly bool PyGenericServicesDefaultValue; //Field offset: 0x2A
	private static readonly bool DeprecatedDefaultValue; //Field offset: 0x2B
	private static readonly bool CcEnableArenasDefaultValue; //Field offset: 0x2C
	private static readonly string ObjcClassPrefixDefaultValue; //Field offset: 0x30
	private static readonly string CsharpNamespaceDefaultValue; //Field offset: 0x38
	private static readonly string SwiftPrefixDefaultValue; //Field offset: 0x40
	private static readonly string PhpClassPrefixDefaultValue; //Field offset: 0x48
	private static readonly string PhpNamespaceDefaultValue; //Field offset: 0x50
	private static readonly string PhpMetadataNamespaceDefaultValue; //Field offset: 0x58
	private static readonly string RubyPackageDefaultValue; //Field offset: 0x60
	private static readonly FieldCodec<UninterpretedOption> _repeated_uninterpretedOption_codec; //Field offset: 0x68
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	internal ExtensionSet<FileOptions> _extensions; //Field offset: 0x18
	private int _hasBits0; //Field offset: 0x20
	private string javaPackage_; //Field offset: 0x28
	private string javaOuterClassname_; //Field offset: 0x30
	private bool javaMultipleFiles_; //Field offset: 0x38
	private bool javaGenerateEqualsAndHash_; //Field offset: 0x39
	private bool javaStringCheckUtf8_; //Field offset: 0x3A
	private OptimizeMode optimizeFor_; //Field offset: 0x3C
	private string goPackage_; //Field offset: 0x40
	private bool ccGenericServices_; //Field offset: 0x48
	private bool javaGenericServices_; //Field offset: 0x49
	private bool pyGenericServices_; //Field offset: 0x4A
	private bool deprecated_; //Field offset: 0x4B
	private bool ccEnableArenas_; //Field offset: 0x4C
	private string objcClassPrefix_; //Field offset: 0x50
	private string csharpNamespace_; //Field offset: 0x58
	private string swiftPrefix_; //Field offset: 0x60
	private string phpClassPrefix_; //Field offset: 0x68
	private string phpNamespace_; //Field offset: 0x70
	private string phpMetadataNamespace_; //Field offset: 0x78
	private string rubyPackage_; //Field offset: 0x80
	private FeatureSet features_; //Field offset: 0x88
	private readonly RepeatedField<UninterpretedOption> uninterpretedOption_; //Field offset: 0x90

	private ExtensionSet<FileOptions> _Extensions
	{
		private get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CcEnableArenas
	{
		 get { } //Length: 112
		 set { } //Length: 24
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CcGenericServices
	{
		 get { } //Length: 112
		 set { } //Length: 24
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string CsharpNamespace
	{
		 get { } //Length: 100
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Deprecated
	{
		 get { } //Length: 112
		 set { } //Length: 24
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FeatureSet Features
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string GoPackage
	{
		 get { } //Length: 100
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCcEnableArenas
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCcGenericServices
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCsharpNamespace
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeprecated
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGoPackage
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Obsolete]
	public bool HasJavaGenerateEqualsAndHash
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasJavaGenericServices
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasJavaMultipleFiles
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasJavaOuterClassname
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasJavaPackage
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasJavaStringCheckUtf8
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasObjcClassPrefix
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOptimizeFor
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPhpClassPrefix
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPhpMetadataNamespace
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPhpNamespace
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPyGenericServices
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRubyPackage
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSwiftPrefix
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Obsolete]
	public bool JavaGenerateEqualsAndHash
	{
		 get { } //Length: 112
		 set { } //Length: 24
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool JavaGenericServices
	{
		 get { } //Length: 112
		 set { } //Length: 24
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool JavaMultipleFiles
	{
		 get { } //Length: 112
		 set { } //Length: 24
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string JavaOuterClassname
	{
		 get { } //Length: 100
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string JavaPackage
	{
		 get { } //Length: 100
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool JavaStringCheckUtf8
	{
		 get { } //Length: 112
		 set { } //Length: 24
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ObjcClassPrefix
	{
		 get { } //Length: 100
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OptimizeMode OptimizeFor
	{
		 get { } //Length: 112
		 set { } //Length: 20
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FileOptions> Parser
	{
		 get { } //Length: 88
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 76
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string PhpClassPrefix
	{
		 get { } //Length: 100
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string PhpMetadataNamespace
	{
		 get { } //Length: 100
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string PhpNamespace
	{
		 get { } //Length: 100
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool PyGenericServices
	{
		 get { } //Length: 112
		 set { } //Length: 24
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string RubyPackage
	{
		 get { } //Length: 100
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string SwiftPrefix
	{
		 get { } //Length: 100
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<UninterpretedOption> UninterpretedOption
	{
		 get { } //Length: 8
	}

	private static FileOptions() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FileOptions(FileOptions other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FileOptions() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCcEnableArenas() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCcGenericServices() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCsharpNamespace() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecated() { }

	public override void ClearExtension(Extension<FileOptions, TValue> extension) { }

	public override void ClearExtension(RepeatedExtension<FileOptions, TValue> extension) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGoPackage() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Obsolete]
	public void ClearJavaGenerateEqualsAndHash() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearJavaGenericServices() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearJavaMultipleFiles() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearJavaOuterClassname() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearJavaPackage() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearJavaStringCheckUtf8() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearObjcClassPrefix() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOptimizeFor() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPhpClassPrefix() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPhpMetadataNamespace() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPhpNamespace() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPyGenericServices() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRubyPackage() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSwiftPrefix() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override FileOptions Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(FileOptions other) { }

	private ExtensionSet<FileOptions> get__Extensions() { }

	public bool get_CcEnableArenas() { }

	public bool get_CcGenericServices() { }

	public string get_CsharpNamespace() { }

	public bool get_Deprecated() { }

	public static MessageDescriptor get_Descriptor() { }

	public FeatureSet get_Features() { }

	public string get_GoPackage() { }

	public bool get_HasCcEnableArenas() { }

	public bool get_HasCcGenericServices() { }

	public bool get_HasCsharpNamespace() { }

	public bool get_HasDeprecated() { }

	public bool get_HasGoPackage() { }

	public bool get_HasJavaGenerateEqualsAndHash() { }

	public bool get_HasJavaGenericServices() { }

	public bool get_HasJavaMultipleFiles() { }

	public bool get_HasJavaOuterClassname() { }

	public bool get_HasJavaPackage() { }

	public bool get_HasJavaStringCheckUtf8() { }

	public bool get_HasObjcClassPrefix() { }

	public bool get_HasOptimizeFor() { }

	public bool get_HasPhpClassPrefix() { }

	public bool get_HasPhpMetadataNamespace() { }

	public bool get_HasPhpNamespace() { }

	public bool get_HasPyGenericServices() { }

	public bool get_HasRubyPackage() { }

	public bool get_HasSwiftPrefix() { }

	public bool get_JavaGenerateEqualsAndHash() { }

	public bool get_JavaGenericServices() { }

	public bool get_JavaMultipleFiles() { }

	public string get_JavaOuterClassname() { }

	public string get_JavaPackage() { }

	public bool get_JavaStringCheckUtf8() { }

	public string get_ObjcClassPrefix() { }

	public OptimizeMode get_OptimizeFor() { }

	public static MessageParser<FileOptions> get_Parser() { }

	public string get_PhpClassPrefix() { }

	public string get_PhpMetadataNamespace() { }

	public string get_PhpNamespace() { }

	public bool get_PyGenericServices() { }

	public string get_RubyPackage() { }

	public string get_SwiftPrefix() { }

	public RepeatedField<UninterpretedOption> get_UninterpretedOption() { }

	public override TValue GetExtension(Extension<FileOptions, TValue> extension) { }

	public override RepeatedField<TValue> GetExtension(RepeatedExtension<FileOptions, TValue> extension) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	public override RepeatedField<TValue> GetOrInitializeExtension(RepeatedExtension<FileOptions, TValue> extension) { }

	public override bool HasExtension(Extension<FileOptions, TValue> extension) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(FileOptions other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_CcEnableArenas(bool value) { }

	public void set_CcGenericServices(bool value) { }

	public void set_CsharpNamespace(string value) { }

	public void set_Deprecated(bool value) { }

	public void set_Features(FeatureSet value) { }

	public void set_GoPackage(string value) { }

	public void set_JavaGenerateEqualsAndHash(bool value) { }

	public void set_JavaGenericServices(bool value) { }

	public void set_JavaMultipleFiles(bool value) { }

	public void set_JavaOuterClassname(string value) { }

	public void set_JavaPackage(string value) { }

	public void set_JavaStringCheckUtf8(bool value) { }

	public void set_ObjcClassPrefix(string value) { }

	public void set_OptimizeFor(OptimizeMode value) { }

	public void set_PhpClassPrefix(string value) { }

	public void set_PhpMetadataNamespace(string value) { }

	public void set_PhpNamespace(string value) { }

	public void set_PyGenericServices(bool value) { }

	public void set_RubyPackage(string value) { }

	public void set_SwiftPrefix(string value) { }

	public override void SetExtension(Extension<FileOptions, TValue> extension, TValue value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

