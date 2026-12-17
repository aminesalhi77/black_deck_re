namespace BlackDeck.UI;

public sealed class BattleCardUIAbilityIconData : IBattleCardUIAbilityIconData
{
	public string IconName { get; }

	public ConfigEnums.BattleCardEffectBoostType BoostType { get; private set; }

	public BattleCardUIAbilityIconData(string iconName, ConfigEnums.BattleCardEffectBoostType boostType)
	{
	}

	public void UpdateBoostType(ConfigEnums.BattleCardEffectBoostType boostType)
	{
	}
}
