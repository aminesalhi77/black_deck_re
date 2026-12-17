namespace System.Net.Security;

internal class SecurityBuffer
{
	public int size; //Field offset: 0x10
	public SecurityBufferType type; //Field offset: 0x14
	public Byte[] token; //Field offset: 0x18
	public SafeHandle unmanagedToken; //Field offset: 0x20
	public int offset; //Field offset: 0x28

	public SecurityBuffer(Byte[] data, SecurityBufferType tokentype) { }

	public SecurityBuffer(int size, SecurityBufferType tokentype) { }

	public SecurityBuffer(ChannelBinding binding) { }

}

