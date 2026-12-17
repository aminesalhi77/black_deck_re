namespace System.Net.NetworkInformation;

internal sealed class MacOsNetworkInterface : UnixNetworkInterface
{
	private uint _ifa_flags; //Field offset: 0x2C

	public virtual OperationalStatus OperationalStatus
	{
		 get { } //Length: 20
	}

	internal MacOsNetworkInterface(string name, uint ifa_flags) { }

	public virtual OperationalStatus get_OperationalStatus() { }

}

