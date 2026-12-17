namespace BlackDeck.UI;

public class ArrowsParticlesUI : PoolElement
{
	[Nullable(1)]
	private readonly Dictionary<ParticleArrowType, ParticlePlay> _particlesByEnum; //Field offset: 0x50
	private ParticleArrowType _type; //Field offset: 0x58

	public ArrowsParticlesUI() { }

	[CompilerGenerated]
	private void <Destroy>b__5_0() { }

	public void Destroy() { }

	public virtual void OnCreate() { }

	public void Play(ParticleArrowType type) { }

	public virtual void ResetElement() { }

	private void Stop() { }

}

