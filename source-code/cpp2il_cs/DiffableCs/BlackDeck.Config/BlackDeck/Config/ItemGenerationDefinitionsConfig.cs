namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ItemGenerationDefinitions", menuName = "ScriptableObject/Equipment/ItemGenerationDefinitions", order = 101)]
[Nullable(0)]
[NullableContext(1)]
public class ItemGenerationDefinitionsConfig : BaseConfig, IConfigItemGenerationDefinitions, IAutoConfigurable
{
	[SerializeField]
	private List<ItemGenerationDefinitionConfig> _itemGenerationDefinitionConfig; //Field offset: 0x18

	public override IReadOnlyList<IConfigItemGenerationDefinition> ItemGenerationDefinitionConfig
	{
		 get { } //Length: 8
	}

	public ItemGenerationDefinitionsConfig() { }

	public override IConfigItemGenerationDefinition Get(string id) { }

	public override IReadOnlyList<IConfigItemGenerationDefinition> get_ItemGenerationDefinitionConfig() { }

	public override void UpdateConfig(bool strict) { }

}

