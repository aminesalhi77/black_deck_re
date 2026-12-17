namespace BlackDeck.UI;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class MiniGameUtils
{
	private const float ATTACK_IN_DURATION = 0.4; //Field offset: 0x0
	private const float SCALE_IN_DURATION = 0.3; //Field offset: 0x0
	private const float ATTACK_OUT_DURATION = 0.2; //Field offset: 0x0
	private const float SCALE_OUT_DURATION = 0.060000002; //Field offset: 0x0

	[Extension]
	public static string GetFactorSymbol(LootFactorType lootFactorType) { }

	public static Sequence PlayAttackIn(Transform attackCard, Transform defenceCard) { }

	public static Sequence PlayAttackOut(Transform attackCard, Transform defenceCard, Vector3 basePosition) { }

}

