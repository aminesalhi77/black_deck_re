namespace System.Net.NetworkInformation;

public abstract class NetworkInterface
{
	public virtual string Name => null;

	public virtual OperationalStatus OperationalStatus => (OperationalStatus)0;

	public virtual NetworkInterfaceType NetworkInterfaceType => (NetworkInterfaceType)0;

	public static NetworkInterface[] GetAllNetworkInterfaces()
	{
		return null;
	}

	public virtual PhysicalAddress GetPhysicalAddress()
	{
		return null;
	}
}
