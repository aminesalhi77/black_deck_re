namespace System.Net.NetworkInformation;

internal sealed class AixNetworkInterface : UnixNetworkInterface
{
	private uint _ifa_flags;

	private int _ifru_mtu;

	public override OperationalStatus OperationalStatus => (OperationalStatus)0;

	internal AixNetworkInterface(string name, uint ifa_flags, int ifru_mtu)
		: base(null)
	{
	}
}
