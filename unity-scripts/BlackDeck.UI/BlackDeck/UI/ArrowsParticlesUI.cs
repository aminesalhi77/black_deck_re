using System.Collections.Generic;

namespace BlackDeck.UI;

public class ArrowsParticlesUI : PoolElement
{
	private readonly Dictionary<ConfigEnums.ParticleArrowType, ParticlePlay> _particlesByEnum;

	private ConfigEnums.ParticleArrowType _type;

	public override void OnCreate()
	{
	}

	public void Play(ConfigEnums.ParticleArrowType type)
	{
	}

	private void Stop()
	{
	}

	public void Destroy()
	{
	}

	public override void ResetElement()
	{
	}
}
