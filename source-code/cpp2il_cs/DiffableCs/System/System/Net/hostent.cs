namespace System.Net;

internal struct hostent
{
	public IntPtr h_name; //Field offset: 0x0
	public IntPtr h_aliases; //Field offset: 0x8
	public short h_addrtype; //Field offset: 0x10
	public short h_length; //Field offset: 0x12
	public IntPtr h_addr_list; //Field offset: 0x18

}

