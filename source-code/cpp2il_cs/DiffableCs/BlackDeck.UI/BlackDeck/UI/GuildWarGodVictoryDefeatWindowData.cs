namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarGodVictoryDefeatWindowData : VictoryDefeatWindowData
{
	[CompilerGenerated]
	private readonly string <WarId>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly IReadOnlyList<IDeckCard> <EnemyDeckCards>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly int <AltarTotalDamage>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly int <EnemyAltarStartHp>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	private readonly int <ReceivedPoints>k__BackingField; //Field offset: 0x78

	public int AltarTotalDamage
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int EnemyAltarStartHp
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<IDeckCard> EnemyDeckCards
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int ReceivedPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string WarId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public GuildWarGodVictoryDefeatWindowData(bool isVictory, string warId, IReadOnlyList<IDeckCard> enemyDeckCards, int altarTotalDamage, int receivedPoints, int enemyAltarStartHp) { }

	[CompilerGenerated]
	public int get_AltarTotalDamage() { }

	[CompilerGenerated]
	public int get_EnemyAltarStartHp() { }

	[CompilerGenerated]
	public IReadOnlyList<IDeckCard> get_EnemyDeckCards() { }

	[CompilerGenerated]
	public int get_ReceivedPoints() { }

	[CompilerGenerated]
	public string get_WarId() { }

}

