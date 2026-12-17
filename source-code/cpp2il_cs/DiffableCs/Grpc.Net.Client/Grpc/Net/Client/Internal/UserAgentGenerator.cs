namespace Grpc.Net.Client.Internal;

[Nullable(0)]
[NullableContext(1)]
internal static class UserAgentGenerator
{

	[CompilerGenerated]
	internal static string <GetUserAgentString>g__GetClrVersion|1_0(Version clrVersion) { }

	[CompilerGenerated]
	internal static string <GetUserAgentString>g__GetProcessArch|1_1(Architecture processArch) { }

	private static string GetFrameworkDescription(string frameworkDescription) { }

	private static string GetFrameworkName(string frameworkName) { }

	private static string GetGrpcDotNetVersion(string assemblyVersion) { }

	private static string GetOS() { }

	internal static string GetUserAgentString() { }

	[NullableContext(2)]
	internal static string GetUserAgentString(Architecture processArch, Version clrVersion, string assemblyVersion, string runtimeInformation, string frameworkName, string operatingSystem) { }

}

