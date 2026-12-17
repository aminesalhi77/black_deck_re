using System;

namespace UnityEngine.Rendering;

public struct RenderQueueRange : IEquatable<RenderQueueRange>
{
	private int m_LowerBound;

	private int m_UpperBound;

	public static readonly int minimumBound;

	public static readonly int maximumBound;

	public static RenderQueueRange all => default;

	public bool Equals(RenderQueueRange other)
	{
		return false;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
