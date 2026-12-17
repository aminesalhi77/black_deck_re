namespace System.Net.NetworkInformation;

internal class AixNetworkInterfaceAPI : UnixNetworkInterfaceAPI
{

	public AixNetworkInterfaceAPI() { }

	private static void ByteArrayCopy(Byte* dst, Byte* src, int elements) { }

	public static int close(int fd) { }

	public virtual NetworkInterface[] GetAllNetworkInterfaces() { }

	public static int ioctl(int fd, AixIoctlRequest request, ref int arg) { }

	public static int ioctl(int fd, AixIoctlRequest request, ref ifconf arg) { }

	public static int ioctl(int fd, AixIoctlRequest request, ref ifreq_flags arg) { }

	public static int ioctl(int fd, AixIoctlRequest request, ref ifreq_mtu arg) { }

	public static int socket(AixAddressFamily family, int type, int protocol) { }

}

