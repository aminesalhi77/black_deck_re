using System.Collections.Generic;
using System.Diagnostics;

namespace Google.Protobuf.Reflection;

[DebuggerDisplay("Count = {fullNameToMessageMap.Count}")]
[DebuggerTypeProxy(typeof(TypeRegistryDebugView))]
public sealed class TypeRegistry
{
	private sealed class TypeRegistryDebugView
	{
	}

	private readonly Dictionary<string, MessageDescriptor> fullNameToMessageMap;

	public static TypeRegistry Empty { get; }

	private TypeRegistry(Dictionary<string, MessageDescriptor> fullNameToMessageMap)
	{
	}

	public MessageDescriptor Find(string fullName)
	{
		return null;
	}
}
