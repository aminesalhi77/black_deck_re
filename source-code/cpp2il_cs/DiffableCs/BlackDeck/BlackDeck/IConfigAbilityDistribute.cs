namespace BlackDeck;

[NullableContext(1)]
public interface IConfigAbilityDistribute
{

	public IReadOnlyList<IConfigAbilityBase> Abilities
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigAbilityBase> get_Abilities() { }

}

