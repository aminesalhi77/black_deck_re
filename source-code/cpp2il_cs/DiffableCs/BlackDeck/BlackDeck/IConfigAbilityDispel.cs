namespace BlackDeck;

[NullableContext(1)]
public interface IConfigAbilityDispel
{

	public IReadOnlyList<IAbilitiesTargetTags> DispelTargetTags
	{
		 get { } //Length: 0
	}

	public bool IsShowFX
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IAbilitiesTargetTags> get_DispelTargetTags() { }

	public bool get_IsShowFX() { }

}

