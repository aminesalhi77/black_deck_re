namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BattleCardUIAbilityIcon : BaseElement
{
	[SerializeField]
	private DownloadImage image; //Field offset: 0x30
	[SerializeField]
	[Space]
	private CanvasGroup boostEffectCanvasGroup; //Field offset: 0x38
	[SerializeField]
	private ParticlePlay boostEffectParticle; //Field offset: 0x40
	[SerializeField]
	[Space]
	private CanvasGroup deboostEffectCanvasGroup; //Field offset: 0x48
	[SerializeField]
	private ParticlePlay deboostEffectParticle; //Field offset: 0x50

	public BattleCardUIAbilityIcon() { }

	private void DisableBoostEffect(CanvasGroup canvasGroup, ParticlePlay effectParticle) { }

	private void EnableBoostEffect(CanvasGroup canvasGroup, ParticlePlay effectParticle) { }

	public virtual void ResetElement() { }

	public void SetBoostEffect(BattleCardEffectBoostType boostType) { }

	public void SetSprite(string spriteName) { }

}

