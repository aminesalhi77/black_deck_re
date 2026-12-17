using System.Diagnostics.CodeAnalysis;

namespace Sentry.Internal;

internal static class AotHelper
{
	internal static bool IsTrimmed { get; }

	static AotHelper()
	{
	}

	[UnconditionalSuppressMessage("Trimming", "IL2026: RequiresUnreferencedCode", Justification = "Non-trimmable code is avoided at runtime")]
	private static bool CheckIsTrimmed()
	{
		return false;
	}
}
