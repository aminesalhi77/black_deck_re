namespace System.Net.NetworkInformation;

internal class LinuxNetworkInterfaceAPI : UnixNetworkInterfaceAPI
{

	public LinuxNetworkInterfaceAPI() { }

	private static void FreeInterfaceAddresses(IntPtr ifap) { }

	public virtual NetworkInterface[] GetAllNetworkInterfaces() { }

	private static int GetInterfaceAddresses(out IntPtr ifap) { }

}

