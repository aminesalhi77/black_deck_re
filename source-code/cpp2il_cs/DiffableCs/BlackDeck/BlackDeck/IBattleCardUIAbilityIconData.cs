namespace BlackDeck;

[NullableContext(1)]
public interface IBattleCardUIAbilityIconData
{

	public BattleCardEffectBoostType BoostType
	{
		 get { } //Length: 0
	}

	public string IconName
	{
		 get { } //Length: 0
	}

	public BattleCardEffectBoostType get_BoostType() { }

	public string get_IconName() { }

}

