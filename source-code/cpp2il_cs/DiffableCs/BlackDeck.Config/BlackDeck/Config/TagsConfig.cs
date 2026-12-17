namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "TagsConfig", menuName = "ScriptableObject/Main/TagsConfig", order = 0)]
[Nullable(0)]
[NullableContext(1)]
internal class TagsConfig : BaseConfig, IConfigTags
{
	[Header("Game tags")]
	[SerializeField]
	private List<String> cardTags; //Field offset: 0x18

	public override IReadOnlyList<String> CardTags
	{
		 get { } //Length: 8
	}

	public TagsConfig() { }

	public override IReadOnlyList<String> get_CardTags() { }

}

