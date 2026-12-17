using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Diagnostics;

public readonly struct ActivityLink : IEquatable<ActivityLink>
{
	[CompilerGenerated]
	private readonly IEnumerable<KeyValuePair<string, object>> Tags__BackingField;

	public ActivityContext Context { get; }

	public IEnumerable<KeyValuePair<string, object?>>? Tags
	{
		[CompilerGenerated]
		get
		{
			return Tags__BackingField;
		}
	}

	public override bool Equals([NotNullWhen(true)] object? obj)
	{
		return false;
	}

	public bool Equals(ActivityLink value)
	{
		return false;
	}

	public static bool operator ==(ActivityLink left, ActivityLink right)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
