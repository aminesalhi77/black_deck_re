namespace System.Reflection.Metadata;

internal readonly struct ModuleDefinitionHandle : IEquatable<ModuleDefinitionHandle>
{
	private readonly int _rowId = 0;

	internal ModuleDefinitionHandle(int rowId)
	{
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(ModuleDefinitionHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
