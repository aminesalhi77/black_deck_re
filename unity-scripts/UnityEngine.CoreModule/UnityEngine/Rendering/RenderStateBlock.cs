using System;

namespace UnityEngine.Rendering;

public struct RenderStateBlock : IEquatable<RenderStateBlock>
{
	private BlendState m_BlendState;

	private RasterState m_RasterState;

	private DepthState m_DepthState;

	private StencilState m_StencilState;

	private int m_StencilReference;

	private RenderStateMask m_Mask;

	public bool Equals(RenderStateBlock other)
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
