using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace Google.Protobuf.Reflection;

public sealed class MessageDescriptor : DescriptorBase
{
	[DebuggerTypeProxy(typeof(FieldCollectionDebugView))]
	[DebuggerDisplay("Count = {InFieldNumberOrder().Count}")]
	public sealed class FieldCollection
	{
		private sealed class FieldCollectionDebugView
		{
		}

		private readonly MessageDescriptor messageDescriptor;

		public FieldDescriptor this[int number] => null;

		internal FieldCollection(MessageDescriptor messageDescriptor)
		{
		}

		public IList<FieldDescriptor> InDeclarationOrder()
		{
			return null;
		}

		public IList<FieldDescriptor> InFieldNumberOrder()
		{
			return null;
		}
	}

	private static readonly HashSet<string> WellKnownTypeNames;

	private readonly IList<FieldDescriptor> fieldsInDeclarationOrder;

	private readonly IList<FieldDescriptor> fieldsInNumberOrder;

	private readonly IDictionary<string, FieldDescriptor> jsonFieldMap;

	private readonly MessageDescriptor ContainingType;

	private readonly int RealOneofCount;

	public override string Name => null;

	internal DescriptorProto Proto { get; }

	[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicMethods | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.NonPublicProperties)]
	public Type ClrType { get; }

	public MessageParser Parser { get; }

	internal bool IsWellKnownType => false;

	internal bool IsWrapperType => false;

	public bool IsMapEntry => false;

	public FieldCollection Fields { get; }

	public ExtensionCollection Extensions { get; }

	public IList<MessageDescriptor> NestedTypes { get; }

	public IList<EnumDescriptor> EnumTypes { get; }

	public IList<OneofDescriptor> Oneofs { get; }

	internal MessageDescriptor(DescriptorProto proto, FileDescriptor file, MessageDescriptor parent, int typeIndex, GeneratedClrTypeInfo generatedCodeInfo)
		: base(null, null, 0, null)
	{
	}

	private static ReadOnlyDictionary<string, FieldDescriptor> CreateJsonFieldMap(IList<FieldDescriptor> fields)
	{
		return null;
	}

	internal override IReadOnlyList<DescriptorBase> GetNestedDescriptorListForField(int fieldNumber)
	{
		return null;
	}

	public FieldDescriptor FindFieldByName(string name)
	{
		return null;
	}

	public FieldDescriptor FindFieldByNumber(int number)
	{
		return null;
	}

	internal void CrossLink()
	{
	}
}
