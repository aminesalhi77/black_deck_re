namespace Sentry.Internal.Extensions;

[Extension]
internal static class PEDebugImageDataExtensions
{

	[Extension]
	[NullableContext(2)]
	internal static DebugImage ToDebugImage(PEDebugImageData imageData, string codeFile, Nullable<Guid> moduleVersionId) { }

}

