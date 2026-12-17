using System.ComponentModel;
using System.Runtime.InteropServices;

namespace System.Net.NetworkInformation;

[System.MonoTODO("IPv6 support is missing")]
public class Ping : Component, IDisposable
{
	private struct cap_user_header_t
	{
		public uint version;

		public int pid;
	}

	private struct cap_user_data_t
	{
		public uint effective;

		public uint permitted;

		public uint inheritable;
	}

	private static readonly string[] PingBinPaths;

	private static readonly string PingBinPath;

	private static bool canSendPrivileged;

	private ushort identifier;

	private static readonly byte[] default_buffer;

	static Ping()
	{
	}

	[PreserveSig]
	private static extern int capget(ref cap_user_header_t header, ref cap_user_data_t data);

	private static void CheckLinuxCapabilities()
	{
	}

	void IDisposable.Dispose()
	{
	}
}
