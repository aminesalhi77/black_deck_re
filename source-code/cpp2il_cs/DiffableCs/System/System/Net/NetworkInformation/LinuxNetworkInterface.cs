namespace System.Net.NetworkInformation;

internal sealed class LinuxNetworkInterface : UnixNetworkInterface
{
	private string iface_path; //Field offset: 0x30
	private string iface_operstate_path; //Field offset: 0x38
	private string iface_flags_path; //Field offset: 0x40

	internal string IfacePath
	{
		internal get { } //Length: 8
	}

	public virtual OperationalStatus OperationalStatus
	{
		 get { } //Length: 816
	}

	internal LinuxNetworkInterface(string name) { }

	internal string get_IfacePath() { }

	public virtual OperationalStatus get_OperationalStatus() { }

	internal static string ReadLine(string path) { }

	private static bool unitydroid_get_network_interface_up_state(string ifname, ref bool is_up) { }

}

