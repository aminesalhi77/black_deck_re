namespace Sentry.Reflection;

[EditorBrowsable(EditorBrowsableState::Never (1))]
[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class AssemblyExtensions
{

	[Extension]
	public static SdkVersion GetNameAndVersion(Assembly asm) { }

	[Extension]
	internal static string GetVersion(Assembly assembly) { }

}

