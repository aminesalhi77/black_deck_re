namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ItemGenerationWeights", menuName = "ScriptableObject/Equipment/ItemGenerationWeights", order = 101)]
[Nullable(0)]
[NullableContext(1)]
public class ItemGenerationWeightsConfig : BaseConfig, IConfigItemGenerationWeights, IAutoConfigurable
{
	[SerializeField]
	private List<ItemGenerationWeightConfig> itemGenerationWeight; //Field offset: 0x18

	public override IReadOnlyList<IConfigItemGenerationWeight> ItemGenerationWeight
	{
		 get { } //Length: 8
	}

	public ItemGenerationWeightsConfig() { }

	public override IReadOnlyList<IConfigItemGenerationWeight> Get(string id, WeightItemType type) { }

	public override IReadOnlyList<IConfigItemGenerationWeight> get_ItemGenerationWeight() { }

	public override void UpdateConfig(bool strict) { }

}

