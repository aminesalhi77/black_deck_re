namespace BlackDeck;

[NullableContext(1)]
public interface IConfigAbilitySuppress
{

	public bool IsShowFX
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IAbilitiesTargetTags> SuppressTargetTags
	{
		 get { } //Length: 0
	}

	public bool get_IsShowFX() { }

	public IReadOnlyList<IAbilitiesTargetTags> get_SuppressTargetTags() { }

}

