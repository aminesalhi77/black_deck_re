namespace System.Net;

internal static class NclUtilities
{
	private static ContextCallback s_ContextRelativeDemandCallback; //Field offset: 0x0
	private const int HostNameBufferLength = 256; //Field offset: 0x0
	private static IPAddress[] _LocalAddresses; //Field offset: 0x8
	private static object _LocalAddressesLock; //Field offset: 0x10
	internal static string _LocalDomainName; //Field offset: 0x18

	internal static ContextCallback ContextRelativeDemandCallback
	{
		internal get { } //Length: 200
	}

	internal static bool HasShutdownStarted
	{
		internal get { } //Length: 56
	}

	internal static IPAddress[] LocalAddresses
	{
		internal get { } //Length: 1228
	}

	private static object LocalAddressesLock
	{
		private get { } //Length: 156
	}

	private static void DemandCallback(object state) { }

	internal static ContextCallback get_ContextRelativeDemandCallback() { }

	internal static bool get_HasShutdownStarted() { }

	internal static IPAddress[] get_LocalAddresses() { }

	private static object get_LocalAddressesLock() { }

	private static IPHostEntry GetLocalHost() { }

	internal static bool GuessWhetherHostIsLoopback(string host) { }

	internal static bool IsAddressLocal(IPAddress ipAddress) { }

	internal static bool IsClientFault(SecurityStatus error) { }

	internal static bool IsCredentialFailure(SecurityStatus error) { }

	internal static bool IsFatal(Exception exception) { }

	internal static bool IsThreadPoolLow() { }

}

