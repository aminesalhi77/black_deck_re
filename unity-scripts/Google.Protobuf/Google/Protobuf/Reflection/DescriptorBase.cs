using System.Collections.Generic;
using System.Diagnostics;

namespace Google.Protobuf.Reflection;

[DebuggerDisplay("Type = {GetType().Name,nq}, FullName = {FullName}")]
public abstract class DescriptorBase : IDescriptor
{
	private readonly int Index;

	internal FeatureSetDescriptor Features { get; }

	public abstract string Name { get; }

	public string FullName { get; }

	public FileDescriptor File { get; }

	internal DescriptorBase(FileDescriptor file, string fullName, int index, FeatureSetDescriptor features)
	{
	}

	internal virtual IReadOnlyList<DescriptorBase> GetNestedDescriptorListForField(int fieldNumber)
	{
		return null;
	}
}
