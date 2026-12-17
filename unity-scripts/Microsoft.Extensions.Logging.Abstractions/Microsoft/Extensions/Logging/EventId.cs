using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Extensions.Logging;

public readonly struct EventId(int id, string? name = null)
{
	public int Id { get; } = 0;

	public string? Name { get; } = null;

	public override string ToString()
	{
		return null;
	}

	public bool Equals(EventId other)
	{
		return false;
	}

	public override bool Equals([NotNullWhen(true)] object? obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
