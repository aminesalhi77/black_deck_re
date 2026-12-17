namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class ConfigTrophyRoad : BaseConfig, IConfigTrophyRoad, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<String, Int32> <>9__39_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <OnAfterDeserialize>b__39_0(string x) { }

	}

	[FromCsv("%BackgroundColor")]
	[SerializeField]
	private Color backgroundColor; //Field offset: 0x18
	[FromCsv("MainColor")]
	[SerializeField]
	private Color mainColor; //Field offset: 0x28
	[FromCsv("ExtraColor1")]
	[SerializeField]
	private Color extraColor1; //Field offset: 0x38
	[FromCsv("ExtraColor2")]
	[SerializeField]
	private Color extraColor2; //Field offset: 0x48
	[FromCsv("%HubPanelColor")]
	[SerializeField]
	private Color hubPanelColor; //Field offset: 0x58
	[FromCsv("HubPatternColor")]
	[SerializeField]
	private Color hubPatternColor; //Field offset: 0x68
	[FromCsv("HubLightColor")]
	[SerializeField]
	private Color hubLightColor; //Field offset: 0x78
	[FromCsv("HubParticleColor")]
	[SerializeField]
	private Color hubParticleColor; //Field offset: 0x88
	[FromCsv("SpecialRewards")]
	[SerializeField]
	private Int32[] specialRewards; //Field offset: 0x98
	[FromCsv("ProgressCurrency")]
	[SerializeField]
	private string progressSoftCurrencyId; //Field offset: 0xA0
	[FromCsv("HoursToCollectRewards")]
	[SerializeField]
	private int hoursToCollectRewards; //Field offset: 0xA8
	[HideInInspector]
	[SerializeField]
	private string specialRewardsRaw; //Field offset: 0xB0
	[SerializeField]
	private LootPackageConfig bonusLootConfig; //Field offset: 0xB8

	public override Color BackgroundColor
	{
		 get { } //Length: 12
	}

	public override ILootPackage BonusLootConfig
	{
		 get { } //Length: 8
	}

	public override Color ExtraColor1
	{
		 get { } //Length: 12
	}

	public override Color ExtraColor2
	{
		 get { } //Length: 12
	}

	public override int HoursToCollectRewards
	{
		 get { } //Length: 8
	}

	public override Color HubLightColor
	{
		 get { } //Length: 12
	}

	public override Color HubPanelColor
	{
		 get { } //Length: 12
	}

	public override Color HubParticleColor
	{
		 get { } //Length: 12
	}

	public override Color HubPatternColor
	{
		 get { } //Length: 12
	}

	public override Color MainColor
	{
		 get { } //Length: 12
	}

	public override string ProgressSoftCurrencyId
	{
		 get { } //Length: 8
	}

	public override Int32[] SpecialRewards
	{
		 get { } //Length: 8
	}

	public ConfigTrophyRoad() { }

	public override Color get_BackgroundColor() { }

	public override ILootPackage get_BonusLootConfig() { }

	public override Color get_ExtraColor1() { }

	public override Color get_ExtraColor2() { }

	public override int get_HoursToCollectRewards() { }

	public override Color get_HubLightColor() { }

	public override Color get_HubPanelColor() { }

	public override Color get_HubParticleColor() { }

	public override Color get_HubPatternColor() { }

	public override Color get_MainColor() { }

	public override string get_ProgressSoftCurrencyId() { }

	public override Int32[] get_SpecialRewards() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	public void Setup(LootPackageConfig lootConfig) { }

	public void Validate(string eventId) { }

}

