using System;

namespace Google.Protobuf.Reflection;

public sealed class DescriptorValidationException : Exception
{
	private readonly string ProblemSymbolName;

	private readonly string Description;

	internal DescriptorValidationException(IDescriptor problemDescriptor, string description)
	{
	}
}
