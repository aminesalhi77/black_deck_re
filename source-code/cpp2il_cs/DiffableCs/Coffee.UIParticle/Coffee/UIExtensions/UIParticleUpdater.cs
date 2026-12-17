namespace Coffee.UIExtensions;

[Nullable(0)]
[NullableContext(1)]
internal static class UIParticleUpdater
{
	private static readonly List<UIParticle> s_ActiveParticles; //Field offset: 0x0
	private static MaterialPropertyBlock s_Mpb; //Field offset: 0x8
	private static Particle[] s_Particles; //Field offset: 0x10
	private static int frameCount; //Field offset: 0x18

	private static UIParticleUpdater() { }

	private static void BakeMesh(UIParticle particle) { }

	private static bool CanBakeMesh(ParticleSystemRenderer renderer) { }

	private static Matrix4x4 GetScaledMatrix(ParticleSystem particle) { }

	[RuntimeInitializeOnLoadMethod]
	private static void InitializeOnLoad() { }

	private static void ModifyScale(UIParticle particle) { }

	private static void Refresh() { }

	private static void Refresh(UIParticle particle) { }

	public static void Register(UIParticle particle) { }

	public static void Unregister(UIParticle particle) { }

}

