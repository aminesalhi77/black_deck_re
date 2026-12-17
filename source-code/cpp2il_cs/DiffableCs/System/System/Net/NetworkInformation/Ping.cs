namespace System.Net.NetworkInformation;

[MonoTODO("IPv6 support is missing")]
public class Ping : Component, IDisposable
{
	private struct cap_user_data_t
	{
		public uint effective; //Field offset: 0x0
		public uint permitted; //Field offset: 0x4
		public uint inheritable; //Field offset: 0x8

	}

	private struct cap_user_header_t
	{
		public uint version; //Field offset: 0x0
		public int pid; //Field offset: 0x4

	}

	private static readonly String[] PingBinPaths; //Field offset: 0x0
	private static readonly string PingBinPath; //Field offset: 0x8
	private static bool canSendPrivileged; //Field offset: 0x10
	private static readonly Byte[] default_buffer; //Field offset: 0x18
	private ushort identifier; //Field offset: 0x28

	private static Ping() { }

	public Ping() { }

	private static int capget(ref cap_user_header_t header, ref cap_user_data_t data) { }

	private static void CheckLinuxCapabilities() { }

	private override void System.IDisposable.Dispose() { }

}

