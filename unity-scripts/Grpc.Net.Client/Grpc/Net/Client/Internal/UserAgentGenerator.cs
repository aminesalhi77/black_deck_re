using System;
using System.Runtime.InteropServices;

namespace Grpc.Net.Client.Internal;

internal static class UserAgentGenerator
{
	internal static string GetUserAgentString()
	{
		return null;
	}

	internal static string? GetUserAgentString(Architecture processArch, Version? clrVersion, string? assemblyVersion, string? runtimeInformation, string? frameworkName, string? operatingSystem)
	{
		return null;
	}

	private static string GetGrpcDotNetVersion(string? assemblyVersion)
	{
		return null;
	}

	private static string GetOS()
	{
		return null;
	}

	private static string GetFrameworkName(string? frameworkName)
	{
		return null;
	}

	private static string GetFrameworkDescription(string? frameworkDescription)
	{
		return null;
	}
}
