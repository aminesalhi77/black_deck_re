using System;
using UnityEngine.Internal;

namespace UnityEngine.Rendering;

public struct FilteringSettings([DefaultValue("RenderQueueRange.all")] RenderQueueRange? renderQueueRange = null, int layerMask = -1, uint renderingLayerMask = uint.MaxValue, int excludeMotionVectorObjects = 0) : IEquatable<FilteringSettings>
{
	private RenderQueueRange m_RenderQueueRange = default;

	private int m_LayerMask = 0;

	private uint m_RenderingLayerMask = 0u;

	private int m_ExcludeMotionVectorObjects = 0;

	private SortingLayerRange m_SortingLayerRange = default;

	public bool excludeMotionVectorObjects
	{
		set
		{
		}
	}

	public bool Equals(FilteringSettings other)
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

	public static bool operator ==(FilteringSettings left, FilteringSettings right)
	{
		return false;
	}
}
