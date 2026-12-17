namespace System.Net.NetworkInformation.AixStructs;

internal struct ifreq_flags
{
	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <ifr_name>e__FixedBuffer
	{
		public byte FixedElementField; //Field offset: 0x0

	}

	[FixedBuffer(typeof(byte), 16)]
	public <ifr_name>e__FixedBuffer ifr_name; //Field offset: 0x0
	public uint ifru_flags; //Field offset: 0x10

}

