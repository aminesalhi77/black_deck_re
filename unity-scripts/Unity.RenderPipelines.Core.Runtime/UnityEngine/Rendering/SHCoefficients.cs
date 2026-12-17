using System;

namespace UnityEngine.Rendering;

[Serializable]
public struct SHCoefficients : IEquatable<SHCoefficients>
{
	public Vector4 SHAr = default;

	public Vector4 SHAg = default;

	public Vector4 SHAb = default;

	public Vector4 SHBr = default;

	public Vector4 SHBg = default;

	public Vector4 SHBb = default;

	public Vector4 SHC = default;

	public Vector4 ProbesOcclusion = default;

	public SHCoefficients(SphericalHarmonicsL2 sh)
	{
	}

	public SHCoefficients(SphericalHarmonicsL2 sh, Vector4 probesOcclusion)
	{
	}

	private static Vector4 GetSHA(SphericalHarmonicsL2 sh, int i)
	{
		return default;
	}

	private static Vector4 GetSHB(SphericalHarmonicsL2 sh, int i)
	{
		return default;
	}

	private static Vector4 GetSHC(SphericalHarmonicsL2 sh)
	{
		return default;
	}

	public bool Equals(SHCoefficients other)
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

	public static bool operator ==(SHCoefficients left, SHCoefficients right)
	{
		return false;
	}

	public static bool operator !=(SHCoefficients left, SHCoefficients right)
	{
		return false;
	}
}
