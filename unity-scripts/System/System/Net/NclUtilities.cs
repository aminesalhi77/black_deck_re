using System.Threading;

namespace System.Net;

internal static class NclUtilities
{
	private static ContextCallback s_ContextRelativeDemandCallback;

	private static IPAddress[] _LocalAddresses;

	private static object _LocalAddressesLock;

	private const int HostNameBufferLength = 256;

	internal static string _LocalDomainName;

	internal static bool HasShutdownStarted => false;

	internal static ContextCallback ContextRelativeDemandCallback => null;

	internal static IPAddress[] LocalAddresses => null;

	private static object LocalAddressesLock => null;

	internal static bool IsThreadPoolLow()
	{
		return false;
	}

	internal static bool IsCredentialFailure(SecurityStatus error)
	{
		return false;
	}

	internal static bool IsClientFault(SecurityStatus error)
	{
		return false;
	}

	private static void DemandCallback(object state)
	{
	}

	internal static bool GuessWhetherHostIsLoopback(string host)
	{
		return false;
	}

	internal static bool IsFatal(Exception exception)
	{
		return false;
	}

	internal static bool IsAddressLocal(IPAddress ipAddress)
	{
		return false;
	}

	private static IPHostEntry GetLocalHost()
	{
		return null;
	}
}
