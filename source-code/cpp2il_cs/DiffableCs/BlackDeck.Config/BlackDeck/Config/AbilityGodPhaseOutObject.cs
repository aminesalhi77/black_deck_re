namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "GodPhaseOut", menuName = "ScriptableObject/PassiveAbilities/GodPhaseOut", order = 60)]
public class AbilityGodPhaseOutObject : AbilityPhaseOutObject
{

	public virtual AbilityPhaseOutType PhaseOutType
	{
		 get { } //Length: 8
	}

	public AbilityGodPhaseOutObject() { }

	public virtual AbilityPhaseOutType get_PhaseOutType() { }

}

