namespace System.Globalization;

[Serializable]
public sealed class SortVersion : IEquatable<SortVersion>
{
	private int m_NlsVersion;

	private Guid m_SortId;

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(SortVersion other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator ==(SortVersion left, SortVersion right)
	{
		return false;
	}

	public static bool operator !=(SortVersion left, SortVersion right)
	{
		return false;
	}
}
