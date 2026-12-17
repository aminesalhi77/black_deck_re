namespace System.Reflection.Metadata;

internal readonly struct MethodDebugInformationHandle : IEquatable<MethodDebugInformationHandle>
{
	private readonly int _rowId = 0;

	public bool IsNil => false;

	internal int RowId => 0;

	private MethodDebugInformationHandle(int rowId)
	{
	}

	internal static MethodDebugInformationHandle FromRowId(int rowId)
	{
		return default;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(MethodDebugInformationHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
