namespace System.Net.NetworkInformation;

internal class MacOsNetworkInterfaceAPI : UnixNetworkInterfaceAPI
{
	protected readonly int AF_INET6;

	public MacOsNetworkInterfaceAPI()
	{
	}

	protected MacOsNetworkInterfaceAPI(int AF_INET6)
	{
	}

	public override NetworkInterface[] GetAllNetworkInterfaces()
	{
		return null;
	}
}
