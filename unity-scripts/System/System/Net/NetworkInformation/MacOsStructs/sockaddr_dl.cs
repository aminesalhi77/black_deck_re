namespace System.Net.NetworkInformation.MacOsStructs;

internal struct sockaddr_dl
{
	public byte sdl_len;

	public byte sdl_family;

	public ushort sdl_index;

	public byte sdl_type;

	public byte sdl_nlen;

	public byte sdl_alen;

	public byte sdl_slen;

	public byte[] sdl_data;

	internal void Read(IntPtr ptr)
	{
	}
}
