namespace BlackDeck;

public interface IBattleCardUIAbilityIconData
{
	string IconName { get; }

	ConfigEnums.BattleCardEffectBoostType BoostType { get; }
}
