namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "LootPackages", menuName = "ScriptableObject/LootPackages", order = 3)]
[Nullable(0)]
[NullableContext(1)]
public class LootPackagesConfig : BaseConfig, ILootPackages, IAutoConfigurable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		[Nullable(0)]
		public string id; //Field offset: 0x10

		public <>c__DisplayClass2_0() { }

		[NullableContext(0)]
		internal bool <Get>b__0(LootPackageConfig c) { }

	}

	[SerializeField]
	private List<LootPackageConfig> lootPackageConfig; //Field offset: 0x18
	private readonly Dictionary<String, ILootPackage> _lootPackageCache; //Field offset: 0x20

	public override IReadOnlyList<ILootPackage> LootPackageConfigs
	{
		 get { } //Length: 8
	}

	public LootPackagesConfig() { }

	public override ILootPackage Get(string id) { }

	public override IReadOnlyList<ILootPackage> get_LootPackageConfigs() { }

	public override void UpdateConfig(bool strict) { }

}

