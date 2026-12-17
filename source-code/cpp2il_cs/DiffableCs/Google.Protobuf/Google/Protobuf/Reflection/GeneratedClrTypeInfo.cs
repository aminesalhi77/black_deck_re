namespace Google.Protobuf.Reflection;

[DebuggerDisplay("ClrType = {ClrType}")]
public sealed class GeneratedClrTypeInfo
{
	private static readonly String[] EmptyNames; //Field offset: 0x0
	private static readonly GeneratedClrTypeInfo[] EmptyCodeInfo; //Field offset: 0x8
	private static readonly Extension[] EmptyExtensions; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Type <ClrType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly MessageParser <Parser>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly String[] <PropertyNames>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Extension[] <Extensions>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly String[] <OneofNames>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly GeneratedClrTypeInfo[] <NestedTypes>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly Type[] <NestedEnums>k__BackingField; //Field offset: 0x40

	[DynamicallyAccessedMembers(1547)]
	public Type ClrType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Extension[] Extensions
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Type[] NestedEnums
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public GeneratedClrTypeInfo[] NestedTypes
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public String[] OneofNames
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MessageParser Parser
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public String[] PropertyNames
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private static GeneratedClrTypeInfo() { }

	public GeneratedClrTypeInfo(Type clrType, MessageParser parser, String[] propertyNames, String[] oneofNames, Type[] nestedEnums, Extension[] extensions, GeneratedClrTypeInfo[] nestedTypes) { }

	public GeneratedClrTypeInfo(Type[] nestedEnums, Extension[] extensions, GeneratedClrTypeInfo[] nestedTypes) { }

	[CompilerGenerated]
	public Type get_ClrType() { }

	[CompilerGenerated]
	public Extension[] get_Extensions() { }

	[CompilerGenerated]
	public Type[] get_NestedEnums() { }

	[CompilerGenerated]
	public GeneratedClrTypeInfo[] get_NestedTypes() { }

	[CompilerGenerated]
	public String[] get_OneofNames() { }

	[CompilerGenerated]
	public MessageParser get_Parser() { }

	[CompilerGenerated]
	public String[] get_PropertyNames() { }

}

