namespace System.Net;

internal class SecChannelBindings
{
	internal int dwInitiatorAddrType; //Field offset: 0x10
	internal int cbInitiatorLength; //Field offset: 0x14
	internal int dwInitiatorOffset; //Field offset: 0x18
	internal int dwAcceptorAddrType; //Field offset: 0x1C
	internal int cbAcceptorLength; //Field offset: 0x20
	internal int dwAcceptorOffset; //Field offset: 0x24
	internal int cbApplicationDataLength; //Field offset: 0x28
	internal int dwApplicationDataOffset; //Field offset: 0x2C

	public SecChannelBindings() { }

}

