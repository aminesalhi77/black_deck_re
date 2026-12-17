using UnityEngine;

namespace BlackDeck.UI;

public class BattleCardUIAbilityIcon : BaseElement
{
	[SerializeField]
	private DownloadImage image;

	[SerializeField]
	[Space]
	private CanvasGroup boostEffectCanvasGroup;

	[SerializeField]
	private ParticlePlay boostEffectParticle;

	[SerializeField]
	[Space]
	private CanvasGroup deboostEffectCanvasGroup;

	[SerializeField]
	private ParticlePlay deboostEffectParticle;

	public void SetSprite(string spriteName)
	{
	}

	public void SetBoostEffect(ConfigEnums.BattleCardEffectBoostType boostType)
	{
	}

	public override void ResetElement()
	{
	}

	private void EnableBoostEffect(CanvasGroup canvasGroup, ParticlePlay effectParticle)
	{
	}

	private void DisableBoostEffect(CanvasGroup canvasGroup, ParticlePlay effectParticle)
	{
	}
}
