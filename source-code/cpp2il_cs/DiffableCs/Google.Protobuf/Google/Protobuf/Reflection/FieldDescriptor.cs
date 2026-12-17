namespace Google.Protobuf.Reflection;

public sealed class FieldDescriptor : DescriptorBase, IComparable<FieldDescriptor>
{
	private EnumDescriptor enumType; //Field offset: 0x30
	private MessageDescriptor extendeeType; //Field offset: 0x38
	private MessageDescriptor messageType; //Field offset: 0x40
	private IFieldAccessor accessor; //Field offset: 0x48
	[CompilerGenerated]
	private readonly MessageDescriptor <ContainingType>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly OneofDescriptor <ContainingOneof>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly string <JsonName>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly string <PropertyName>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly FieldDescriptorProto <Proto>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly Extension <Extension>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private FieldType <FieldType>k__BackingField; //Field offset: 0x80

	public IFieldAccessor Accessor
	{
		 get { } //Length: 8
	}

	public OneofDescriptor ContainingOneof
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MessageDescriptor ContainingType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MessageDescriptor ExtendeeType
	{
		 get { } //Length: 116
	}

	public Extension Extension
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int FieldNumber
	{
		 get { } //Length: 28
	}

	public private FieldType FieldType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool HasPresence
	{
		 get { } //Length: 144
	}

	public bool IsMap
	{
		 get { } //Length: 52
	}

	public bool IsRepeated
	{
		 get { } //Length: 40
	}

	public string JsonName
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MessageDescriptor MessageType
	{
		 get { } //Length: 104
	}

	public virtual string Name
	{
		 get { } //Length: 28
	}

	public string PropertyName
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal FieldDescriptorProto Proto
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	public OneofDescriptor RealContainingOneof
	{
		 get { } //Length: 32
	}

	internal FieldDescriptor(FieldDescriptorProto proto, FileDescriptor file, MessageDescriptor parent, int index, string propertyName, Extension extension) { }

	public override int CompareTo(FieldDescriptor other) { }

	private IFieldAccessor CreateAccessor() { }

	internal void CrossLink() { }

	public IFieldAccessor get_Accessor() { }

	[CompilerGenerated]
	public OneofDescriptor get_ContainingOneof() { }

	[CompilerGenerated]
	public MessageDescriptor get_ContainingType() { }

	public MessageDescriptor get_ExtendeeType() { }

	[CompilerGenerated]
	public Extension get_Extension() { }

	public int get_FieldNumber() { }

	[CompilerGenerated]
	public FieldType get_FieldType() { }

	public bool get_HasPresence() { }

	public bool get_IsMap() { }

	public bool get_IsRepeated() { }

	[CompilerGenerated]
	public string get_JsonName() { }

	public MessageDescriptor get_MessageType() { }

	public virtual string get_Name() { }

	[CompilerGenerated]
	public string get_PropertyName() { }

	[CompilerGenerated]
	internal FieldDescriptorProto get_Proto() { }

	public OneofDescriptor get_RealContainingOneof() { }

	private static FeatureSetDescriptor GetDirectParentFeatures(FieldDescriptorProto proto, FileDescriptor file, MessageDescriptor parent) { }

	private static FieldType GetFieldTypeFromProtoType(Type type) { }

	private static FeatureSet InferFeatures(FileDescriptor file, FieldDescriptorProto proto) { }

	[CompilerGenerated]
	private void set_FieldType(FieldType value) { }

}

