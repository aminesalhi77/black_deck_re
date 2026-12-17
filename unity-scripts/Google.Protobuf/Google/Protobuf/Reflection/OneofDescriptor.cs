using System.Collections.Generic;

namespace Google.Protobuf.Reflection;

public sealed class OneofDescriptor : DescriptorBase
{
	private MessageDescriptor containingType;

	private IList<FieldDescriptor> fields;

	private readonly OneofAccessor accessor;

	public override string Name => null;

	internal OneofDescriptorProto Proto { get; }

	public MessageDescriptor ContainingType => null;

	public IList<FieldDescriptor> Fields => null;

	public bool IsSynthetic { get; }

	public OneofAccessor Accessor => null;

	internal OneofDescriptor(OneofDescriptorProto proto, FileDescriptor file, MessageDescriptor parent, int index, string clrName)
		: base(null, null, 0, null)
	{
	}

	internal void CrossLink()
	{
	}

	private OneofAccessor CreateAccessor(string clrName)
	{
		return null;
	}
}
