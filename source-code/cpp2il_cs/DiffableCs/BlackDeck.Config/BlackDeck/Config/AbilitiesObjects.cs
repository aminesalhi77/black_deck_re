namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class AbilitiesObjects : IAbilitiesObjects
{
	[SerializeField]
	private int level; //Field offset: 0x10
	[SerializeField]
	private int ascension; //Field offset: 0x14
	[SerializeField]
	private List<AbilityBaseObject> abilities; //Field offset: 0x18

	public override IReadOnlyList<IConfigAbilityBase> Abilities
	{
		 get { } //Length: 8
	}

	public override int Ascension
	{
		 get { } //Length: 8
	}

	public override string ID
	{
		 get { } //Length: 108
	}

	public override int Level
	{
		 get { } //Length: 8
	}

	public AbilitiesObjects() { }

	public override IReadOnlyList<IConfigAbilityBase> get_Abilities() { }

	public override int get_Ascension() { }

	public override string get_ID() { }

	public override int get_Level() { }

}

