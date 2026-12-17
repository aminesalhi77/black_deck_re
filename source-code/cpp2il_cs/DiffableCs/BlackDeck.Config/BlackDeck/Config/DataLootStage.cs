namespace BlackDeck.Config;

public class DataLootStage : DataLoot, IDataLootStage, IDataLoot, ISerializationCallbackReceiver
{
	[SerializeField]
	private int staminaCost; //Field offset: 0x18
	[Nullable(1)]
	[SerializeField]
	internal DataCardUpgradeAfterBattleConfig cardUpgradeAfterBattle; //Field offset: 0x20
	private ObscuredInt _obscuredStaminaCost; //Field offset: 0x28

	[Nullable(1)]
	private override IDataCardUpgradeAfterBattleConfig BlackDeck.IDataLootStage.CardUpgradeAfterBattle
	{
		[NullableContext(1)]
		private get { } //Length: 8
	}

	public override int StaminaCost
	{
		 get { } //Length: 48
	}

	[NullableContext(1)]
	internal DataLootStage(int staminaCost, List<DataLootConfig> loot) { }

	[NullableContext(1)]
	private override IDataCardUpgradeAfterBattleConfig BlackDeck.IDataLootStage.get_CardUpgradeAfterBattle() { }

	public override int get_StaminaCost() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

