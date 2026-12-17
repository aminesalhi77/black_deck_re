namespace BlackDeck;

[NullableContext(1)]
public interface IBattleWindowAnimation
{

	public void AttackScale(IBattleCardUI cardUI, float duration) { }

	public void BaseAttack(IBattleCardUI attackCardUI, IBattleCardUI targetCardUI, BattleTeamType attackCardTeamType, Action onCompleteHit, Action onCompleteFull) { }

	public void EffectArrow(RectTransform start, RectTransform finish, ParticleArrowType type, Action onCompleteHit, bool overhead = false) { }

	public void EffectArrow(Vector3 start, Vector3 finish, ParticleArrowType type, Action onCompleteHit, bool overhead = false) { }

	public void MoveToPositionFast(IBattleCardUI cardUI) { }

	public void RangedAttack(IBattleCardUI attackCardUI, IBattleCardUI targetCardUI, BattleTeamType attackCardTeamType, ParticleArrowType type, Action onCompleteHit, Action onCompleteFull) { }

	public void ScaleShakeAnimation(IBattleCardUI cardUI) { }

	public void ShakeUI(bool full = true) { }

	public void ShakeUIGuildBossAttack() { }

}

