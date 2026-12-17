namespace Sentry.PlatformAbstractions;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class RuntimeInfo
{
	private static readonly Regex RuntimeParseRegex; //Field offset: 0x0

	private static RuntimeInfo() { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal static string <GetNetCoreVersion>g__RemovePrefixOrNull|4_0(string value, string prefix) { }

	private static SentryRuntime GetFromEnvironmentVariable() { }

	[NullableContext(2)]
	private static SentryRuntime GetFromMonoRuntime() { }

	[NullableContext(2)]
	private static SentryRuntime GetFromRuntimeInformation() { }

	private static string GetNetCoreVersion(SentryRuntime runtime) { }

	internal static SentryRuntime GetRuntime() { }

	[NullableContext(2)]
	internal static SentryRuntime Parse(string rawRuntimeDescription, string name = null) { }

	[Extension]
	internal static SentryRuntime WithAdditionalProperties(SentryRuntime runtime) { }

}

