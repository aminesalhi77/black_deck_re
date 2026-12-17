using System.Net.NetworkInformation.AixStructs;
using System.Runtime.InteropServices;

namespace System.Net.NetworkInformation;

internal class AixNetworkInterfaceAPI : UnixNetworkInterfaceAPI
{
	[PreserveSig]
	public static extern int socket(AixAddressFamily family, int type, int protocol);

	[PreserveSig]
	public static extern int close(int fd);

	[PreserveSig]
	public static extern int ioctl(int fd, AixIoctlRequest request, ref int arg);

	[PreserveSig]
	public static extern int ioctl(int fd, AixIoctlRequest request, ref ifconf arg);

	[PreserveSig]
	public static extern int ioctl(int fd, AixIoctlRequest request, ref ifreq_flags arg);

	[PreserveSig]
	public static extern int ioctl(int fd, AixIoctlRequest request, ref ifreq_mtu arg);

	private unsafe static void ByteArrayCopy(byte* dst, byte* src, int elements)
	{
	}

	public override NetworkInterface[] GetAllNetworkInterfaces()
	{
		return null;
	}
}
