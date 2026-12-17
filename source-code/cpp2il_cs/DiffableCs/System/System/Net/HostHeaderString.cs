namespace System.Net;

internal class HostHeaderString
{
	private bool m_Converted; //Field offset: 0x10
	private string m_String; //Field offset: 0x18
	private Byte[] m_Bytes; //Field offset: 0x20

	internal int ByteCount
	{
		internal get { } //Length: 36
	}

	internal Byte[] Bytes
	{
		internal get { } //Length: 24
	}

	internal string String
	{
		internal get { } //Length: 8
		internal set { } //Length: 40
	}

	internal HostHeaderString() { }

	internal HostHeaderString(string s) { }

	private void Convert() { }

	internal void Copy(Byte[] destBytes, int destByteIndex) { }

	internal int get_ByteCount() { }

	internal Byte[] get_Bytes() { }

	internal string get_String() { }

	private void Init(string s) { }

	internal void set_String(string value) { }

}

