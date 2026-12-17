using System;

namespace UnityEngine.Rendering;

public struct SortingSettings(Camera camera) : IEquatable<SortingSettings>
{
	private Matrix4x4 m_WorldToCameraMatrix = default;

	private Vector3 m_CameraPosition = default;

	private Vector3 m_CustomAxis = default;

	private SortingCriteria m_Criteria = SortingCriteria.None;

	private DistanceMetric m_DistanceMetric = DistanceMetric.Perspective;

	public SortingCriteria criteria
	{
		get
		{
			return SortingCriteria.None;
		}
		set
		{
		}
	}

	public bool Equals(SortingSettings other)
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
