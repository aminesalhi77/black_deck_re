using System.Runtime.InteropServices;

namespace System.Net.NetworkInformation.AixStructs;

[StructLayout((LayoutKind)2, Size = 20)]
internal struct ifreq_mtu
{
	[FieldOffset(0)]
	public unsafe fixed byte ifr_name[16];

	[FieldOffset(16)]
	public int ifru_mtu;
}
