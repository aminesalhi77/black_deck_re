namespace System.Net.NetworkInformation;

internal abstract class UnixNetworkInterfaceAPI : NetworkInterfaceFactory
{

	protected UnixNetworkInterfaceAPI() { }

	protected static void freeifaddrs(IntPtr ifap) { }

	protected static int getifaddrs(out IntPtr ifap) { }

}

