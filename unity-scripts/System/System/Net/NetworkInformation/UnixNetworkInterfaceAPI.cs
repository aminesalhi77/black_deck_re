using System.Runtime.InteropServices;

namespace System.Net.NetworkInformation;

internal abstract class UnixNetworkInterfaceAPI : NetworkInterfaceFactory
{
	[PreserveSig]
	protected static extern int getifaddrs(out IntPtr ifap);

	[PreserveSig]
	protected static extern void freeifaddrs(IntPtr ifap);
}
