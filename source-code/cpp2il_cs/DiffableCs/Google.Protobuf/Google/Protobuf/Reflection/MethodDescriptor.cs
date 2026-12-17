namespace Google.Protobuf.Reflection;

public sealed class MethodDescriptor : DescriptorBase
{
	[CompilerGenerated]
	private readonly ServiceDescriptor <Service>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private MessageDescriptor <InputType>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private MessageDescriptor <OutputType>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private MethodDescriptorProto <Proto>k__BackingField; //Field offset: 0x48

	private MessageDescriptor InputType
	{
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public virtual string Name
	{
		 get { } //Length: 28
	}

	private MessageDescriptor OutputType
	{
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal MethodDescriptorProto Proto
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal MethodDescriptor(MethodDescriptorProto proto, FileDescriptor file, ServiceDescriptor parent, int index) { }

	internal void CrossLink() { }

	public virtual string get_Name() { }

	[CompilerGenerated]
	internal MethodDescriptorProto get_Proto() { }

	[CompilerGenerated]
	private void set_InputType(MessageDescriptor value) { }

	[CompilerGenerated]
	private void set_OutputType(MessageDescriptor value) { }

	[CompilerGenerated]
	private void set_Proto(MethodDescriptorProto value) { }

}

