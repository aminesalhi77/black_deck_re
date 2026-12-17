namespace Google.Protobuf.Reflection;

public sealed class EnumValueDescriptor : DescriptorBase
{
	[CompilerGenerated]
	private readonly EnumValueDescriptorProto <Proto>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly EnumDescriptor <EnumDescriptor>k__BackingField; //Field offset: 0x38

	public EnumDescriptor EnumDescriptor
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public virtual string Name
	{
		 get { } //Length: 28
	}

	public int Number
	{
		 get { } //Length: 28
	}

	internal EnumValueDescriptorProto Proto
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal EnumValueDescriptor(EnumValueDescriptorProto proto, FileDescriptor file, EnumDescriptor parent, int index) { }

	[CompilerGenerated]
	public EnumDescriptor get_EnumDescriptor() { }

	public virtual string get_Name() { }

	public int get_Number() { }

	[CompilerGenerated]
	internal EnumValueDescriptorProto get_Proto() { }

}

