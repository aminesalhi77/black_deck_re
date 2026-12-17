using System.Collections.Generic;
using UnityEngine;

namespace Coffee.UIExtensions;

internal static class UIParticleUpdater
{
	private static readonly List<UIParticle> s_ActiveParticles;

	private static MaterialPropertyBlock s_Mpb;

	private static ParticleSystem.Particle[] s_Particles;

	private static int frameCount;

	public static void Register(UIParticle particle)
	{
	}

	public static void Unregister(UIParticle particle)
	{
	}

	[RuntimeInitializeOnLoadMethod]
	private static void InitializeOnLoad()
	{
	}

	private static void Refresh()
	{
	}

	private static void Refresh(UIParticle particle)
	{
	}

	private static void ModifyScale(UIParticle particle)
	{
	}

	private static Matrix4x4 GetScaledMatrix(ParticleSystem particle)
	{
		return default;
	}

	private static void BakeMesh(UIParticle particle)
	{
	}

	private static bool CanBakeMesh(ParticleSystemRenderer renderer)
	{
		return false;
	}
}
