namespace System.Net.NetworkInformation;

public class PhysicalAddress
{
	private byte[] address;

	private bool changed;

	private int hash;

	public static readonly PhysicalAddress None;

	public PhysicalAddress(byte[] address)
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object comparand)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}
