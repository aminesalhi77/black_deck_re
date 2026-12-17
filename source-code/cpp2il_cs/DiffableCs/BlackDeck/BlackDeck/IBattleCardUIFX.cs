namespace BlackDeck;

[NullableContext(1)]
public interface IBattleCardUIFX
{

	public void Deflect(BattleCardUIDeflectEffectType type) { }

	public void SetDeadStatusEffect() { }

	public void SetEffectTurns(int value) { }

	public void SetEffectValue(float value) { }

	public void SetStatusEffect(AbilityType type) { }

	public void StartDaggerSwing(BattleTeamType selfTeamType, RectTransform rect) { }

	public void StatusEffectReset() { }

	public void StopDaggerSwing() { }

}

