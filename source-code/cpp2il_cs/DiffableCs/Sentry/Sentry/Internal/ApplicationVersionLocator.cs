namespace Sentry.Internal;

internal static class ApplicationVersionLocator
{

	[NullableContext(2)]
	internal static string GetCurrent(Assembly asm) { }

}

