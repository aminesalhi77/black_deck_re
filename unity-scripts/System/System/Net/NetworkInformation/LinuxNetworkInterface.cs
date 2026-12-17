namespace System.Net.NetworkInformation;

internal sealed class LinuxNetworkInterface : UnixNetworkInterface
{
	private string iface_path;

	private string iface_operstate_path;

	private string iface_flags_path;

	internal string IfacePath => null;

	public override OperationalStatus OperationalStatus => (OperationalStatus)0;

	private static bool unitydroid_get_network_interface_up_state(string ifname, ref bool is_up)
	{
		return false;
	}

	internal LinuxNetworkInterface(string name)
		: base(null)
	{
	}

	internal static string ReadLine(string path)
	{
		return null;
	}
}
