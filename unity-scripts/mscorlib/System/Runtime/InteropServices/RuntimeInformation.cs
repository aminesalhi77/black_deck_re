namespace System.Runtime.InteropServices;

public static class RuntimeInformation
{
	private static readonly Architecture _osArchitecture;

	private static readonly Architecture _processArchitecture;

	private static readonly OSPlatform _osPlatform;

	public static string FrameworkDescription => null;

	public static string OSDescription => null;

	public static Architecture ProcessArchitecture => Architecture.X86;

	static RuntimeInformation()
	{
	}

	private static string GetRuntimeArchitecture()
	{
		return null;
	}

	private static string GetOSName()
	{
		return null;
	}

	public static bool IsOSPlatform(OSPlatform osPlatform)
	{
		return false;
	}
}
