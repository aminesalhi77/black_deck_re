namespace BlackDeck;

[NullableContext(1)]
public interface IAbilitiesObjects
{

	public IReadOnlyList<IConfigAbilityBase> Abilities
	{
		 get { } //Length: 0
	}

	public int Ascension
	{
		 get { } //Length: 0
	}

	public string ID
	{
		 get { } //Length: 0
	}

	public int Level
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigAbilityBase> get_Abilities() { }

	public int get_Ascension() { }

	public string get_ID() { }

	public int get_Level() { }

}

