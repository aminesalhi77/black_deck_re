namespace BlackDeck;

[NullableContext(1)]
public interface IBattleWindowFX
{

	public void HideDamageBubble(IBattleCardUI cardUI) { }

	public void PlayFX(IBattleCardUI cardUI, CardParticleEffectsType type, bool isFrontFx, Action callback) { }

	public void PlayFX(IBattleCardUI cardUI, CardCanvasEffectsType type) { }

	[NullableContext(2)]
	public void PlayFX(IBattleCardUI cardUI, CardAnimationEffectsType type, Action callback = null, Action animationCallback = null) { }

	public void SetState(bool state, IBattleCardUI cardUI) { }

	public void ShowDamageBubble(IBattleCardUI cardUI, BigNumber damage, BattleCardUIDamageEffectType type) { }

	public void StopFX(IBattleCardUI cardUI, CardCanvasEffectsType type) { }

}

