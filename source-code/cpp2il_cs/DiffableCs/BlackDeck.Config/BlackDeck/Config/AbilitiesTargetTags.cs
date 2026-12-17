namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class AbilitiesTargetTags : IAbilitiesTargetTags
{
	[SerializeField]
	private List<String> tags; //Field offset: 0x10

	public override List<String> Tags
	{
		 get { } //Length: 8
	}

	public AbilitiesTargetTags() { }

	public override List<String> get_Tags() { }

}

