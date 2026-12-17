namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "PhaseOutAbility", menuName = "ScriptableObject/PassiveAbilities/PhaseOutAbility", order = 60)]
public class AbilityPhaseOutObject : AbilityBaseObject, IAbilityPhaseOutObject, IConfigAbilityBase
{

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public override AbilityPhaseOutType PhaseOutType
	{
		 get { } //Length: 8
	}

	public AbilityPhaseOutObject() { }

	public virtual AbilityType get_AbilityType() { }

	public override AbilityPhaseOutType get_PhaseOutType() { }

}

