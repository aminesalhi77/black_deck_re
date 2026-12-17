namespace Google.Protobuf.Reflection;

public sealed class EnumValueDescriptor : DescriptorBase
{
	internal EnumValueDescriptorProto Proto { get; }

	public override string Name => null;

	public int Number => 0;

	public EnumDescriptor EnumDescriptor { get; }

	internal EnumValueDescriptor(EnumValueDescriptorProto proto, FileDescriptor file, EnumDescriptor parent, int index)
		: base(null, null, 0, null)
	{
	}
}
