namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class VersusPopUpControllerWindowData : WindowData
{
	[CompilerGenerated]
	private readonly IReadOnlyList<IBattleCard> <AllyCards>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IReadOnlyList<IBattleCard> <EnemyCards>k__BackingField; //Field offset: 0x18

	public IReadOnlyList<IBattleCard> AllyCards
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<IBattleCard> EnemyCards
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VersusPopUpControllerWindowData(IReadOnlyList<IBattleCard> allyCards, IReadOnlyList<IBattleCard> enemyCards) { }

	[CompilerGenerated]
	public IReadOnlyList<IBattleCard> get_AllyCards() { }

	[CompilerGenerated]
	public IReadOnlyList<IBattleCard> get_EnemyCards() { }

}

