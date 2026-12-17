namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BattleCardUIFX : IBattleCardUIFX
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		[Nullable(0)]
		public BattleCardUIFX <>4__this; //Field offset: 0x10
		public float location; //Field offset: 0x18

		public <>c__DisplayClass8_0() { }

		internal float <StatusEffectUpdate>b__0() { }

		internal void <StatusEffectUpdate>b__1(float x) { }

		internal void <StatusEffectUpdate>g__Action|2() { }

	}

	private readonly BattleCardUI _ui; //Field offset: 0x10
	private readonly Image _cardEffectImage; //Field offset: 0x18
	private readonly UIDissolve _cardEffectUI; //Field offset: 0x20
	private Tween _effectTween; //Field offset: 0x28

	public BattleCardUIFX(BattleCardUI ui) { }

	public override void Deflect(BattleCardUIDeflectEffectType type) { }

	public void ResetElement() { }

	public override void SetDeadStatusEffect() { }

	public override void SetEffectTurns(int value) { }

	public override void SetEffectValue(float value) { }

	public override void SetStatusEffect(AbilityType type) { }

	public override void StartDaggerSwing(BattleTeamType selfTeamType, RectTransform rect) { }

	public override void StatusEffectReset() { }

	private void StatusEffectStop() { }

	private void StatusEffectUpdate(float location, float speed = 0.5) { }

	public override void StopDaggerSwing() { }

}

