namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "CardAbilityConfig", menuName = "ScriptableObject/CardAbilityConfig", order = 42)]
[Nullable(0)]
[NullableContext(1)]
public class CardAbilityConfig : BaseConfig, IConfigCardAbility
{
	[HideInInspector]
	[SerializeField]
	private List<AbilitiesObjects> abilitiesObjects; //Field offset: 0x18

	public override IReadOnlyList<IAbilitiesObjects> Abilities
	{
		 get { } //Length: 8
	}

	public CardAbilityConfig() { }

	public override IReadOnlyList<IAbilitiesObjects> get_Abilities() { }

}

