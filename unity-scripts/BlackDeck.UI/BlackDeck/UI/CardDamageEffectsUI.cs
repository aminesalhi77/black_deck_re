using UnityEngine;

namespace BlackDeck.UI;

public class CardDamageEffectsUI : PoolElement
{
	[Space]
	[SerializeField]
	private BattleCardUIDamageEffect[] cardUIDamageEffects;

	private BigNumber _saveDamage;

	public void Play(IBattleCardUI cardUI, BigNumber damage, BattleCardUIDamageEffectType type)
	{
	}

	private void ResetCallback()
	{
	}

	public override void ResetElement()
	{
	}

	private BattleCardUIDamageEffect GetCardUIDamageEffectByType(BattleCardUIDamageEffectType type)
	{
		return null;
	}
}
