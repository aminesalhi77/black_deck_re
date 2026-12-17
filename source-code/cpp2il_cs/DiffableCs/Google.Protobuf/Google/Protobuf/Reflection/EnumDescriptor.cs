namespace Google.Protobuf.Reflection;

public sealed class EnumDescriptor : DescriptorBase
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public FileDescriptor file; //Field offset: 0x10
		public EnumDescriptor <>4__this; //Field offset: 0x18

		public <>c__DisplayClass0_0() { }

		internal EnumValueDescriptor <.ctor>b__0(EnumValueDescriptorProto value, int i) { }

	}

	[CompilerGenerated]
	private readonly EnumDescriptorProto <Proto>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Type <ClrType>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly MessageDescriptor <ContainingType>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IList<EnumValueDescriptor> <Values>k__BackingField; //Field offset: 0x48

	public virtual string Name
	{
		 get { } //Length: 28
	}

	internal EnumDescriptorProto Proto
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	public IList<EnumValueDescriptor> Values
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal EnumDescriptor(EnumDescriptorProto proto, FileDescriptor file, MessageDescriptor parent, int index, Type clrType) { }

	public virtual string get_Name() { }

	[CompilerGenerated]
	internal EnumDescriptorProto get_Proto() { }

	[CompilerGenerated]
	public IList<EnumValueDescriptor> get_Values() { }

	internal virtual IReadOnlyList<DescriptorBase> GetNestedDescriptorListForField(int fieldNumber) { }

}

