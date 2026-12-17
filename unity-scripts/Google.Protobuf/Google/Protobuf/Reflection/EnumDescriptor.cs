using System;
using System.Collections.Generic;

namespace Google.Protobuf.Reflection;

public sealed class EnumDescriptor : DescriptorBase
{
	private readonly Type ClrType;

	private readonly MessageDescriptor ContainingType;

	internal EnumDescriptorProto Proto { get; }

	public override string Name => null;

	public IList<EnumValueDescriptor> Values { get; }

	internal EnumDescriptor(EnumDescriptorProto proto, FileDescriptor file, MessageDescriptor parent, int index, Type clrType)
		: base(null, null, 0, null)
	{
	}

	internal override IReadOnlyList<DescriptorBase> GetNestedDescriptorListForField(int fieldNumber)
	{
		return null;
	}
}
