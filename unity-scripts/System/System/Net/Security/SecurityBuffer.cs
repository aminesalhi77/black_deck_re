using System.Runtime.InteropServices;
using System.Security.Authentication.ExtendedProtection;

namespace System.Net.Security;

internal class SecurityBuffer
{
	public int size;

	public SecurityBufferType type;

	public byte[] token;

	public SafeHandle unmanagedToken;

	public int offset;

	public SecurityBuffer(byte[] data, SecurityBufferType tokentype)
	{
	}

	public SecurityBuffer(int size, SecurityBufferType tokentype)
	{
	}

	public SecurityBuffer(ChannelBinding binding)
	{
	}
}
