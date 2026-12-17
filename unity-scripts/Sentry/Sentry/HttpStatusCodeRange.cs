using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Sentry;

public readonly struct HttpStatusCodeRange : IEquatable<HttpStatusCodeRange>
{
	public int Start { get; set; } = 0;

	public int End { get; set; } = 0;

	public HttpStatusCodeRange(int start, int end)
	{
	}

	public static implicit operator HttpStatusCodeRange((int Start, int End) range)
	{
		return default;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		return false;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return 0;
	}

	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return false;
	}

	[CompilerGenerated]
	public bool Equals(HttpStatusCodeRange other)
	{
		return false;
	}
}
