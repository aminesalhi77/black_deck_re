namespace BlackDeck;

[NullableContext(1)]
public interface IConfigAbilityResist
{

	public IReadOnlyList<IAbilitiesTargetTags> ResistTargetTags
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IAbilitiesTargetTags> get_ResistTargetTags() { }

}

