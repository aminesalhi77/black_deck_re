namespace System.Net.NetworkInformation;

internal sealed class AixNetworkInterface : UnixNetworkInterface
{
	private uint _ifa_flags; //Field offset: 0x2C
	private int _ifru_mtu; //Field offset: 0x30

	public virtual OperationalStatus OperationalStatus
	{
		 get { } //Length: 20
	}

	internal AixNetworkInterface(string name, uint ifa_flags, int ifru_mtu) { }

	public virtual OperationalStatus get_OperationalStatus() { }

}

