namespace BlackDeck;

[NullableContext(1)]
public interface IConfigCardAbility
{

	public IReadOnlyList<IAbilitiesObjects> Abilities
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IAbilitiesObjects> get_Abilities() { }

}

