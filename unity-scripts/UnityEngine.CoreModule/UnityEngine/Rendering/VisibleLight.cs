using System;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering;

[UsedByNativeCode]
public struct VisibleLight : IEquatable<VisibleLight>
{
	private LightType m_LightType;

	private Color m_FinalColor;

	private Rect m_ScreenRect;

	private Matrix4x4 m_LocalToWorldMatrix;

	private float m_Range;

	private float m_SpotAngle;

	private int m_InstanceId;

	private VisibleLightFlags m_Flags;

	public bool Equals(VisibleLight other)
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
