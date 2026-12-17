namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigFoil", menuName = "ScriptableObject/ConfigFoil")]
[Nullable(0)]
[NullableContext(1)]
internal class ConfigFoil : BaseConfig, IConfigFoil, IAutoConfigurable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<ConfigFoilLevel, Int32> <>9__13_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <get_FoilLevelConfigsCache>b__13_0(ConfigFoilLevel x) { }

	}

	[SerializeField]
	internal ResourceType essenceResourceType; //Field offset: 0x18
	[SerializeField]
	internal string essenceShopPackCategory; //Field offset: 0x20
	[SerializeField]
	[Space]
	internal List<ConfigFoilLevel> configFoilLevels; //Field offset: 0x28
	[Nullable(2)]
	private ConfigFoilLevel[] _foilLevelConfigsCache; //Field offset: 0x30

	public override IReadOnlyList<IConfigFoilLevel> ConfigFoilLevels
	{
		 get { } //Length: 8
	}

	public override ResourceType EssenceResourceType
	{
		 get { } //Length: 8
	}

	public override string EssenceShopPackCategory
	{
		 get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	private ConfigFoilLevel[] FoilLevelConfigsCache
	{
		private get { } //Length: 712
	}

	public override int MaxFoilLevel
	{
		 get { } //Length: 72
	}

	public ConfigFoil() { }

	public override int CalculateReturnEssenceAmount(RarityType rarityType, int foilLevel) { }

	public override IReadOnlyList<IConfigFoilLevel> get_ConfigFoilLevels() { }

	public override ResourceType get_EssenceResourceType() { }

	public override string get_EssenceShopPackCategory() { }

	private ConfigFoilLevel[] get_FoilLevelConfigsCache() { }

	public override int get_MaxFoilLevel() { }

	public override IConfigFoilLevel GetFoilLevelConfigByLevel(int foilLevel) { }

	public override bool IsMaxFoilLevel(int foilLevel) { }

	public override void UpdateConfig(bool strict) { }

}

