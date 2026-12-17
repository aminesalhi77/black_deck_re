using System;

namespace BlackDeck;

public interface IBattleWindowFX
{
	void ShowDamageBubble(IBattleCardUI cardUI, BigNumber damage, BattleCardUIDamageEffectType type);

	void HideDamageBubble(IBattleCardUI cardUI);

	void PlayFX(IBattleCardUI cardUI, ConfigEnums.CardParticleEffectsType type, bool isFrontFx, Action callback);

	void PlayFX(IBattleCardUI cardUI, ConfigEnums.CardCanvasEffectsType type);

	void PlayFX(IBattleCardUI cardUI, ConfigEnums.CardAnimationEffectsType type, Action? callback = null, Action? animationCallback = null);

	void StopFX(IBattleCardUI cardUI, ConfigEnums.CardCanvasEffectsType type);

	void SetState(bool state, IBattleCardUI cardUI);
}
