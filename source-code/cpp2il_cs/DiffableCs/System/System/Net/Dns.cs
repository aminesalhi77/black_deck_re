namespace System.Net;

public static class Dns
{
	private sealed class GetHostAddressesCallback : MulticastDelegate
	{

		public GetHostAddressesCallback(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(string hostName, AsyncCallback callback, object object) { }

		public override IPAddress[] EndInvoke(IAsyncResult result) { }

		public override IPAddress[] Invoke(string hostName) { }

	}

	private sealed class GetHostByNameCallback : MulticastDelegate
	{

		public GetHostByNameCallback(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(string hostName, AsyncCallback callback, object object) { }

		public override IPHostEntry EndInvoke(IAsyncResult result) { }

		public override IPHostEntry Invoke(string hostName) { }

	}

	private sealed class GetHostEntryIPCallback : MulticastDelegate
	{

		public GetHostEntryIPCallback(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(IPAddress hostAddress, AsyncCallback callback, object object) { }

		public override IPHostEntry EndInvoke(IAsyncResult result) { }

		public override IPHostEntry Invoke(IPAddress hostAddress) { }

	}

	private sealed class GetHostEntryNameCallback : MulticastDelegate
	{

		public GetHostEntryNameCallback(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(string hostName, AsyncCallback callback, object object) { }

		public override IPHostEntry EndInvoke(IAsyncResult result) { }

		public override IPHostEntry Invoke(string hostName) { }

	}

	private sealed class ResolveCallback : MulticastDelegate
	{

		public ResolveCallback(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(string hostName, AsyncCallback callback, object object) { }

		public override IPHostEntry EndInvoke(IAsyncResult result) { }

		public override IPHostEntry Invoke(string hostName) { }

	}


	private static Dns() { }

	public static IAsyncResult BeginGetHostAddresses(string hostNameOrAddress, AsyncCallback requestCallback, object state) { }

	[Obsolete("Use BeginGetHostEntry instead")]
	public static IAsyncResult BeginGetHostByName(string hostName, AsyncCallback requestCallback, object stateObject) { }

	public static IAsyncResult BeginGetHostEntry(string hostNameOrAddress, AsyncCallback requestCallback, object stateObject) { }

	public static IAsyncResult BeginGetHostEntry(IPAddress address, AsyncCallback requestCallback, object stateObject) { }

	[Obsolete("Use BeginGetHostEntry instead")]
	public static IAsyncResult BeginResolve(string hostName, AsyncCallback requestCallback, object stateObject) { }

	public static IPAddress[] EndGetHostAddresses(IAsyncResult asyncResult) { }

	[Obsolete("Use EndGetHostEntry instead")]
	public static IPHostEntry EndGetHostByName(IAsyncResult asyncResult) { }

	public static IPHostEntry EndGetHostEntry(IAsyncResult asyncResult) { }

	[Obsolete("Use EndGetHostEntry instead")]
	public static IPHostEntry EndResolve(IAsyncResult asyncResult) { }

	private static void Error_11001(string hostName) { }

	public static IPAddress[] GetHostAddresses(string hostNameOrAddress) { }

	public static Task<IPAddress[]> GetHostAddressesAsync(string hostNameOrAddress) { }

	private static bool GetHostByAddr_icall(string addr, out string h_name, out String[] h_aliases, out String[] h_addr_list, int hint) { }

	[Obsolete("Use GetHostEntry instead")]
	public static IPHostEntry GetHostByAddress(IPAddress address) { }

	[Obsolete("Use GetHostEntry instead")]
	public static IPHostEntry GetHostByAddress(string address) { }

	private static IPHostEntry GetHostByAddressFromString(string address, bool parse) { }

	[Obsolete("Use GetHostEntry instead")]
	public static IPHostEntry GetHostByName(string hostName) { }

	private static bool GetHostByName_icall(string host, out string h_name, out String[] h_aliases, out String[] h_addr_list, int hint) { }

	public static IPHostEntry GetHostEntry(string hostNameOrAddress) { }

	public static IPHostEntry GetHostEntry(IPAddress address) { }

	public static Task<IPHostEntry> GetHostEntryAsync(IPAddress address) { }

	public static Task<IPHostEntry> GetHostEntryAsync(string hostNameOrAddress) { }

	public static string GetHostName() { }

	private static bool GetHostName_icall(out string h_name) { }

	private static IPHostEntry hostent_to_IPHostEntry(string originalHostName, string h_name, String[] h_aliases, String[] h_addrlist) { }

	[Obsolete("Use GetHostEntry instead")]
	public static IPHostEntry Resolve(string hostName) { }

}

