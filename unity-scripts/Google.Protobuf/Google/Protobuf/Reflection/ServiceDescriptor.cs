using System.Collections.Generic;

namespace Google.Protobuf.Reflection;

public sealed class ServiceDescriptor : DescriptorBase
{
	public override string Name => null;

	internal ServiceDescriptorProto Proto { get; }

	public IList<MethodDescriptor> Methods { get; }

	internal ServiceDescriptor(ServiceDescriptorProto proto, FileDescriptor file, int index)
		: base(null, null, 0, null)
	{
	}

	internal override IReadOnlyList<DescriptorBase> GetNestedDescriptorListForField(int fieldNumber)
	{
		return null;
	}

	internal void CrossLink()
	{
	}
}
