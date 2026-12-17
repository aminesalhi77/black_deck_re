using System;
using System.Collections.Generic;

namespace Google.Protobuf.Reflection;

internal sealed class DescriptorPool
{
	private struct EnumValueByNameDescriptorKey : IEquatable<EnumValueByNameDescriptorKey>
	{
		private readonly string name = null;

		private readonly IDescriptor descriptor = null;

		internal EnumValueByNameDescriptorKey(EnumDescriptor descriptor, string valueName)
		{
		}

		public bool Equals(EnumValueByNameDescriptorKey other)
		{
			return false;
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}

	private readonly IDictionary<string, IDescriptor> descriptorsByName;

	private readonly IDictionary<ObjectIntPair<IDescriptor>, FieldDescriptor> fieldsByNumber;

	private readonly IDictionary<ObjectIntPair<IDescriptor>, EnumValueDescriptor> enumValuesByNumber;

	private readonly IDictionary<EnumValueByNameDescriptorKey, EnumValueDescriptor> enumValuesByName;

	private readonly HashSet<FileDescriptor> dependencies;

	internal DescriptorPool(IEnumerable<FileDescriptor> dependencyFiles)
	{
	}

	private void ImportPublicDependencies(FileDescriptor file)
	{
	}

	internal T FindSymbol<T>(string fullName) where T : class
	{
		return null;
	}

	internal void AddPackage(string fullName, FileDescriptor file)
	{
	}

	internal void AddSymbol(IDescriptor descriptor)
	{
	}

	private static string GetDescriptorAlreadyAddedExceptionMessage(IDescriptor descriptor, string fullName, IDescriptor old)
	{
		return null;
	}

	private static void ValidateSymbolName(IDescriptor descriptor)
	{
	}

	internal FieldDescriptor FindFieldByNumber(MessageDescriptor messageDescriptor, int number)
	{
		return null;
	}

	internal void AddFieldByNumber(FieldDescriptor field)
	{
	}

	internal void AddEnumValue(EnumValueDescriptor enumValue)
	{
	}

	internal IDescriptor LookupSymbol(string name, IDescriptor relativeTo)
	{
		return null;
	}
}
