namespace Google.Protobuf.Reflection;

public sealed class MethodDescriptor : DescriptorBase
{
	private readonly ServiceDescriptor Service;

	private MessageDescriptor InputType { set; }

	private MessageDescriptor OutputType { set; }

	internal MethodDescriptorProto Proto { get; private set; }

	public override string Name => null;

	internal MethodDescriptor(MethodDescriptorProto proto, FileDescriptor file, ServiceDescriptor parent, int index)
		: base(null, null, 0, null)
	{
	}

	internal void CrossLink()
	{
	}
}
