using System;

namespace UnityEngine.Rendering;

public struct RenderTargetBlendState : IEquatable<RenderTargetBlendState>
{
	private byte m_WriteMask;

	private byte m_SourceColorBlendMode;

	private byte m_DestinationColorBlendMode;

	private byte m_SourceAlphaBlendMode;

	private byte m_DestinationAlphaBlendMode;

	private byte m_ColorBlendOperation;

	private byte m_AlphaBlendOperation;

	private byte m_Padding;

	public bool Equals(RenderTargetBlendState other)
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
