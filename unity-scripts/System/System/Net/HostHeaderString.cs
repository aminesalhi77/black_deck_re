namespace System.Net;

internal class HostHeaderString
{
	private bool m_Converted;

	private string m_String;

	private byte[] m_Bytes;

	internal string String
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal int ByteCount => 0;

	internal byte[] Bytes => null;

	internal HostHeaderString()
	{
	}

	internal HostHeaderString(string s)
	{
	}

	private void Init(string s)
	{
	}

	private void Convert()
	{
	}

	internal void Copy(byte[] destBytes, int destByteIndex)
	{
	}
}
