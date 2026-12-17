namespace Sentry.Internal;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class ModuleExtensions
{

	[Extension]
	[UnconditionalSuppressMessage("SingleFile", "IL3002: calling members marked with 'RequiresAssemblyFilesAttribute'", Justification = "Non-trimmable code is avoided at runtime")]
	public static string GetNameOrScopeName(Module module) { }

}

