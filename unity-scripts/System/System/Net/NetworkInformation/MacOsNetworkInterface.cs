namespace System.Net.NetworkInformation;

internal sealed class MacOsNetworkInterface : UnixNetworkInterface
{
	private uint _ifa_flags;

	public override OperationalStatus OperationalStatus => (OperationalStatus)0;

	internal MacOsNetworkInterface(string name, uint ifa_flags)
		: base(null)
	{
	}
}
