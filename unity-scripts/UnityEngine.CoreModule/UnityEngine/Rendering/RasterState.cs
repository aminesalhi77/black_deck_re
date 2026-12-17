using System;

namespace UnityEngine.Rendering;

public struct RasterState(CullMode cullingMode = CullMode.Back, int offsetUnits = 0, float offsetFactor = 0f, bool depthClip = true) : IEquatable<RasterState>
{
	public static readonly RasterState defaultValue;

	private CullMode m_CullingMode = CullMode.Off;

	private int m_OffsetUnits = 0;

	private float m_OffsetFactor = 0f;

	private byte m_DepthClip = 0;

	private byte m_Conservative = 0;

	private byte m_Padding1 = 0;

	private byte m_Padding2 = 0;

	public bool Equals(RasterState other)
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
