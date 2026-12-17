namespace System.Net.NetworkInformation.AixStructs;

internal struct ifreq_mtu
{
	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <ifr_name>e__FixedBuffer
	{
		public byte FixedElementField; //Field offset: 0x0

	}

	[FixedBuffer(typeof(byte), 16)]
	public <ifr_name>e__FixedBuffer ifr_name; //Field offset: 0x0
	public int ifru_mtu; //Field offset: 0x10

}

