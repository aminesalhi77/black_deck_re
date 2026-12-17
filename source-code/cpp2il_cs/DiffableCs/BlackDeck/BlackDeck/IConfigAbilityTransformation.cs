namespace BlackDeck;

[NullableContext(1)]
public interface IConfigAbilityTransformation
{

	public bool InheritDamage
	{
		 get { } //Length: 0
	}

	public bool InheritEffects
	{
		 get { } //Length: 0
	}

	public AbilitySkillsInheritSource SkillsInheritSource
	{
		 get { } //Length: 0
	}

	public IConfigCard TransformationCard
	{
		 get { } //Length: 0
	}

	public TransformMode TransformInto
	{
		 get { } //Length: 0
	}

	public bool get_InheritDamage() { }

	public bool get_InheritEffects() { }

	public AbilitySkillsInheritSource get_SkillsInheritSource() { }

	public IConfigCard get_TransformationCard() { }

	public TransformMode get_TransformInto() { }

}

