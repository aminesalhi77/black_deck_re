namespace Sentry.Internal;

internal static class AotHelper
{
	[CompilerGenerated]
	private static readonly bool <IsTrimmed>k__BackingField; //Field offset: 0x0

	internal static bool IsTrimmed
	{
		[CompilerGenerated]
		internal get { } //Length: 88
	}

	private static AotHelper() { }

	[UnconditionalSuppressMessage("Trimming", "IL2026: RequiresUnreferencedCode", Justification = "Non-trimmable code is avoided at runtime")]
	private static bool CheckIsTrimmed() { }

	[CompilerGenerated]
	internal static bool get_IsTrimmed() { }

}

