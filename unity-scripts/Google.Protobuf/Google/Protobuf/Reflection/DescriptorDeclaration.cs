using System.Collections.Generic;

namespace Google.Protobuf.Reflection;

public sealed class DescriptorDeclaration
{
	private readonly IDescriptor Descriptor;

	private readonly int StartColumn;

	private readonly int EndLine;

	private readonly int EndColumn;

	private readonly string LeadingComments;

	private readonly string TrailingComments;

	private readonly IReadOnlyList<string> LeadingDetachedComments;

	public int StartLine { get; }

	private DescriptorDeclaration(IDescriptor descriptor, SourceCodeInfo.Types.Location location)
	{
	}

	internal static DescriptorDeclaration FromProto(IDescriptor descriptor, SourceCodeInfo.Types.Location location)
	{
		return null;
	}
}
