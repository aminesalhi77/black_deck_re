namespace System.Net.NetworkInformation;

internal class LinuxNetworkInterfaceAPI : UnixNetworkInterfaceAPI
{
	private static void FreeInterfaceAddresses(IntPtr ifap)
	{
	}

	private static int GetInterfaceAddresses(out IntPtr ifap)
	{
		ifap = default;
		return 0;
	}

	public override NetworkInterface[] GetAllNetworkInterfaces()
	{
		return null;
	}
}
