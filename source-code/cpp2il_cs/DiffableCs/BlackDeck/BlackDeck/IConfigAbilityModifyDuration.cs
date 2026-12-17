namespace BlackDeck;

[NullableContext(1)]
public interface IConfigAbilityModifyDuration
{

	public IReadOnlyList<IAbilitiesTargetTags> AbilityTargetTags
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IAbilitiesTargetTags> get_AbilityTargetTags() { }

}

