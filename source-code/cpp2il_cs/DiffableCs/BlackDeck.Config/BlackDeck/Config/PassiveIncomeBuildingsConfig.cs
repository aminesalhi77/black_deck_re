namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "PassiveIncomeBuildingsConfig", menuName = "ScriptableObject/PassiveIncomeBuildings/PassiveIncomeBuildingsConfig", order = 102)]
[Nullable(0)]
[NullableContext(1)]
public class PassiveIncomeBuildingsConfig : BaseConfig, IAutoConfigurable, IPassiveIncomeBuildingsConfig
{
	[SerializeField]
	internal List<PassiveIncomeBuilding> passiveIncomeBuildings; //Field offset: 0x18
	[SerializeField]
	internal List<GemMineLevel> gemMineLevels; //Field offset: 0x20
	[SerializeField]
	internal List<SparringPitLevel> sparringPitLevels; //Field offset: 0x28
	[SerializeField]
	[Space]
	private bool isGemMineDisabled; //Field offset: 0x30

	private override IReadOnlyList<IGemMineLevel> BlackDeck.IPassiveIncomeBuildingsConfig.GemMineLevels
	{
		private get { } //Length: 8
	}

	private override IReadOnlyList<IPassiveIncomeBuilding> BlackDeck.IPassiveIncomeBuildingsConfig.PassiveIncomeBuildings
	{
		private get { } //Length: 8
	}

	private override IReadOnlyList<ISparringPitLevel> BlackDeck.IPassiveIncomeBuildingsConfig.SparringPitLevels
	{
		private get { } //Length: 8
	}

	public override bool IsGemMineDisabled
	{
		 get { } //Length: 8
	}

	public PassiveIncomeBuildingsConfig() { }

	private override IReadOnlyList<IGemMineLevel> BlackDeck.IPassiveIncomeBuildingsConfig.get_GemMineLevels() { }

	private override IReadOnlyList<IPassiveIncomeBuilding> BlackDeck.IPassiveIncomeBuildingsConfig.get_PassiveIncomeBuildings() { }

	private override IReadOnlyList<ISparringPitLevel> BlackDeck.IPassiveIncomeBuildingsConfig.get_SparringPitLevels() { }

	public override bool get_IsGemMineDisabled() { }

	public override void UpdateConfig(bool strict) { }

}

