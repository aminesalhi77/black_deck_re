namespace Google.Protobuf.Reflection;

public sealed class ServiceDescriptor : DescriptorBase
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public FileDescriptor file; //Field offset: 0x10
		public ServiceDescriptor <>4__this; //Field offset: 0x18

		public <>c__DisplayClass0_0() { }

		internal MethodDescriptor <.ctor>b__0(MethodDescriptorProto method, int i) { }

	}

	[CompilerGenerated]
	private readonly ServiceDescriptorProto <Proto>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IList<MethodDescriptor> <Methods>k__BackingField; //Field offset: 0x38

	public IList<MethodDescriptor> Methods
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public virtual string Name
	{
		 get { } //Length: 28
	}

	internal ServiceDescriptorProto Proto
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal ServiceDescriptor(ServiceDescriptorProto proto, FileDescriptor file, int index) { }

	internal void CrossLink() { }

	[CompilerGenerated]
	public IList<MethodDescriptor> get_Methods() { }

	public virtual string get_Name() { }

	[CompilerGenerated]
	internal ServiceDescriptorProto get_Proto() { }

	internal virtual IReadOnlyList<DescriptorBase> GetNestedDescriptorListForField(int fieldNumber) { }

}

