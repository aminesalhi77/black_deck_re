using System;

namespace Google.Protobuf.Reflection;

public sealed class FieldDescriptor : DescriptorBase, IComparable<FieldDescriptor>
{
	private EnumDescriptor enumType;

	private MessageDescriptor extendeeType;

	private MessageDescriptor messageType;

	private IFieldAccessor accessor;

	public MessageDescriptor ContainingType { get; }

	public OneofDescriptor ContainingOneof { get; }

	public OneofDescriptor RealContainingOneof => null;

	public string JsonName { get; }

	public string PropertyName { get; }

	public bool HasPresence => false;

	internal FieldDescriptorProto Proto { get; }

	public Extension Extension { get; }

	public override string Name => null;

	public IFieldAccessor Accessor => null;

	public bool IsRepeated => false;

	public bool IsMap => false;

	public FieldType FieldType { get; private set; }

	public int FieldNumber => 0;

	public MessageDescriptor MessageType => null;

	public MessageDescriptor ExtendeeType => null;

	internal FieldDescriptor(FieldDescriptorProto proto, FileDescriptor file, MessageDescriptor parent, int index, string propertyName, Extension extension)
		: base(null, null, 0, null)
	{
	}

	private static FeatureSetDescriptor GetDirectParentFeatures(FieldDescriptorProto proto, FileDescriptor file, MessageDescriptor parent)
	{
		return null;
	}

	private static FeatureSet InferFeatures(FileDescriptor file, FieldDescriptorProto proto)
	{
		return null;
	}

	private static FieldType GetFieldTypeFromProtoType(FieldDescriptorProto.Types.Type type)
	{
		return FieldType.Double;
	}

	public int CompareTo(FieldDescriptor other)
	{
		return 0;
	}

	internal void CrossLink()
	{
	}

	private IFieldAccessor CreateAccessor()
	{
		return null;
	}
}
