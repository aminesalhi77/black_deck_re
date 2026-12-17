namespace BlackDeck.Config;

public class DataCardUpgradeAfterBattleConfig : IDataCardUpgradeAfterBattleConfig, ISerializationCallbackReceiver
{
	[FormerlySerializedAs("_winExp")]
	[FromCsv("Win card exp")]
	[SerializeField]
	internal int winExp; //Field offset: 0x10
	[FormerlySerializedAs("_looseExp")]
	[FromCsv("Loss card exp")]
	[SerializeField]
	internal int looseExp; //Field offset: 0x14
	private ObscuredInt _obscuredWinExp; //Field offset: 0x18
	private ObscuredInt _obscuredLooseExp; //Field offset: 0x2C

	private override int BlackDeck.IDataCardUpgradeAfterBattleConfig.LooseExp
	{
		private get { } //Length: 48
	}

	private override int BlackDeck.IDataCardUpgradeAfterBattleConfig.WinExp
	{
		private get { } //Length: 48
	}

	public DataCardUpgradeAfterBattleConfig() { }

	private override int BlackDeck.IDataCardUpgradeAfterBattleConfig.get_LooseExp() { }

	private override int BlackDeck.IDataCardUpgradeAfterBattleConfig.get_WinExp() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

