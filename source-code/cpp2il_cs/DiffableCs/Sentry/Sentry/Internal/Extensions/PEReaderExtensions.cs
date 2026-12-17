namespace Sentry.Internal.Extensions;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class PEReaderExtensions
{

	[Extension]
	private static PEDebugImageData GetPEDebugImageData(PEReader peReader) { }

	[Extension]
	public static PEDebugImageData TryGetPEDebugImageData(PEReader peReader) { }

}

