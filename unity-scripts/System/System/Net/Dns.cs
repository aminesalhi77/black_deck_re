using System.Threading.Tasks;

namespace System.Net;

public static class Dns
{
	private delegate IPHostEntry GetHostByNameCallback(string hostName);

	private delegate IPHostEntry ResolveCallback(string hostName);

	private delegate IPHostEntry GetHostEntryNameCallback(string hostName);

	private delegate IPHostEntry GetHostEntryIPCallback(IPAddress hostAddress);

	private delegate IPAddress[] GetHostAddressesCallback(string hostName);

	static Dns()
	{
	}

	[Obsolete("Use BeginGetHostEntry instead")]
	public static IAsyncResult BeginGetHostByName(string hostName, AsyncCallback requestCallback, object stateObject)
	{
		return null;
	}

	[Obsolete("Use BeginGetHostEntry instead")]
	public static IAsyncResult BeginResolve(string hostName, AsyncCallback requestCallback, object stateObject)
	{
		return null;
	}

	public static IAsyncResult BeginGetHostAddresses(string hostNameOrAddress, AsyncCallback requestCallback, object state)
	{
		return null;
	}

	public static IAsyncResult BeginGetHostEntry(string hostNameOrAddress, AsyncCallback requestCallback, object stateObject)
	{
		return null;
	}

	public static IAsyncResult BeginGetHostEntry(IPAddress address, AsyncCallback requestCallback, object stateObject)
	{
		return null;
	}

	[Obsolete("Use EndGetHostEntry instead")]
	public static IPHostEntry EndGetHostByName(IAsyncResult asyncResult)
	{
		return null;
	}

	[Obsolete("Use EndGetHostEntry instead")]
	public static IPHostEntry EndResolve(IAsyncResult asyncResult)
	{
		return null;
	}

	public static IPAddress[] EndGetHostAddresses(IAsyncResult asyncResult)
	{
		return null;
	}

	public static IPHostEntry EndGetHostEntry(IAsyncResult asyncResult)
	{
		return null;
	}

	private static bool GetHostByName_icall(string host, out string h_name, out string[] h_aliases, out string[] h_addr_list, int hint)
	{
		h_name = null;
		h_aliases = null;
		h_addr_list = null;
		return false;
	}

	private static bool GetHostByAddr_icall(string addr, out string h_name, out string[] h_aliases, out string[] h_addr_list, int hint)
	{
		h_name = null;
		h_aliases = null;
		h_addr_list = null;
		return false;
	}

	private static bool GetHostName_icall(out string h_name)
	{
		h_name = null;
		return false;
	}

	private static void Error_11001(string hostName)
	{
	}

	private static IPHostEntry hostent_to_IPHostEntry(string originalHostName, string h_name, string[] h_aliases, string[] h_addrlist)
	{
		return null;
	}

	[Obsolete("Use GetHostEntry instead")]
	public static IPHostEntry GetHostByAddress(IPAddress address)
	{
		return null;
	}

	[Obsolete("Use GetHostEntry instead")]
	public static IPHostEntry GetHostByAddress(string address)
	{
		return null;
	}

	private static IPHostEntry GetHostByAddressFromString(string address, bool parse)
	{
		return null;
	}

	public static IPHostEntry GetHostEntry(string hostNameOrAddress)
	{
		return null;
	}

	public static IPHostEntry GetHostEntry(IPAddress address)
	{
		return null;
	}

	public static IPAddress[] GetHostAddresses(string hostNameOrAddress)
	{
		return null;
	}

	[Obsolete("Use GetHostEntry instead")]
	public static IPHostEntry GetHostByName(string hostName)
	{
		return null;
	}

	public static string GetHostName()
	{
		return null;
	}

	[Obsolete("Use GetHostEntry instead")]
	public static IPHostEntry Resolve(string hostName)
	{
		return null;
	}

	public static Task<IPAddress[]> GetHostAddressesAsync(string hostNameOrAddress)
	{
		return null;
	}

	public static Task<IPHostEntry> GetHostEntryAsync(IPAddress address)
	{
		return null;
	}

	public static Task<IPHostEntry> GetHostEntryAsync(string hostNameOrAddress)
	{
		return null;
	}
}
