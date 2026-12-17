namespace BlackDeck.Config;

internal class EvolveClassPointsBonus : IEvolveClassPointsBonus, ISerializationCallbackReceiver
{
	[FromCsv("%EvolveClassPointsBonus")]
	[SerializeField]
	internal RarityType RarityType; //Field offset: 0x10
	[FromCsv("Rank2")]
	[SerializeField]
	internal int Rank2; //Field offset: 0x14
	[FromCsv("Rank3")]
	[SerializeField]
	internal int Rank3; //Field offset: 0x18
	[FromCsv("Rank4")]
	[SerializeField]
	internal int Rank4; //Field offset: 0x1C
	[FromCsv("Rank5")]
	[SerializeField]
	internal int Rank5; //Field offset: 0x20
	[FromCsv("Rank6")]
	[SerializeField]
	internal int Rank6; //Field offset: 0x24
	private ObscuredInt _obscuredRarityType; //Field offset: 0x28
	private ObscuredInt _obscuredRank2; //Field offset: 0x3C
	private ObscuredInt _obscuredRank3; //Field offset: 0x50
	private ObscuredInt _obscuredRank4; //Field offset: 0x64
	private ObscuredInt _obscuredRank5; //Field offset: 0x78
	private ObscuredInt _obscuredRank6; //Field offset: 0x8C

	private override RarityType BlackDeck.IEvolveClassPointsBonus.RarityType
	{
		private get { } //Length: 48
	}

	public EvolveClassPointsBonus() { }

	private override RarityType BlackDeck.IEvolveClassPointsBonus.get_RarityType() { }

	public override int GetBonus(int rank) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

