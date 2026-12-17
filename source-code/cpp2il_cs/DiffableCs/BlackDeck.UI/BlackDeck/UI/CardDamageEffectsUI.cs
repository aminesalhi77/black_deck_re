namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardDamageEffectsUI : PoolElement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public BattleCardUIDamageEffectType type; //Field offset: 0x10

		public <>c__DisplayClass5_0() { }

		[NullableContext(0)]
		internal bool <GetCardUIDamageEffectByType>b__0(BattleCardUIDamageEffect e) { }

	}

	[SerializeField]
	[Space]
	private BattleCardUIDamageEffect[] cardUIDamageEffects; //Field offset: 0x50
	private BigNumber _saveDamage; //Field offset: 0x58

	public CardDamageEffectsUI() { }

	private BattleCardUIDamageEffect GetCardUIDamageEffectByType(BattleCardUIDamageEffectType type) { }

	public void Play(IBattleCardUI cardUI, BigNumber damage, BattleCardUIDamageEffectType type) { }

	private void ResetCallback() { }

	public virtual void ResetElement() { }

}

