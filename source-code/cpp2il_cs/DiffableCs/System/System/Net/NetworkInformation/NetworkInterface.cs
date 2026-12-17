namespace System.Net.NetworkInformation;

public abstract class NetworkInterface
{

	public override string Name
	{
		 get { } //Length: 56
	}

	public override NetworkInterfaceType NetworkInterfaceType
	{
		 get { } //Length: 56
	}

	public override OperationalStatus OperationalStatus
	{
		 get { } //Length: 56
	}

	protected NetworkInterface() { }

	public override string get_Name() { }

	public override NetworkInterfaceType get_NetworkInterfaceType() { }

	public override OperationalStatus get_OperationalStatus() { }

	public static NetworkInterface[] GetAllNetworkInterfaces() { }

	public override PhysicalAddress GetPhysicalAddress() { }

}

