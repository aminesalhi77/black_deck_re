using System.Collections.Generic;

namespace System.Net.NetworkInformation;

internal abstract class UnixNetworkInterface : NetworkInterface
{
	private string name;

	protected List<IPAddress> addresses;

	private byte[] macAddress;

	private NetworkInterfaceType type;

	public override string Name => null;

	public override NetworkInterfaceType NetworkInterfaceType => (NetworkInterfaceType)0;

	internal UnixNetworkInterface(string name)
	{
	}

	internal void AddAddress(IPAddress address)
	{
	}

	internal void SetLinkLayerInfo(int index, byte[] macAddress, NetworkInterfaceType type)
	{
	}

	public override PhysicalAddress GetPhysicalAddress()
	{
		return null;
	}
}
