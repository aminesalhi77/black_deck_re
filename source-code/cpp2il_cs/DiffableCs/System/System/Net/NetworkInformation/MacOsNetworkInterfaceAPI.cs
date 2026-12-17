namespace System.Net.NetworkInformation;

internal class MacOsNetworkInterfaceAPI : UnixNetworkInterfaceAPI
{
	protected readonly int AF_INET6; //Field offset: 0x10

	public MacOsNetworkInterfaceAPI() { }

	protected MacOsNetworkInterfaceAPI(int AF_INET6) { }

	public virtual NetworkInterface[] GetAllNetworkInterfaces() { }

}

