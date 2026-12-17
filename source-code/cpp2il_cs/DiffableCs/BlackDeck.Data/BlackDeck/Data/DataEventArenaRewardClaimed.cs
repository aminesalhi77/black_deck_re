namespace BlackDeck.Data;

public class DataEventArenaRewardClaimed : IDataEventArenaRewardClaimed, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly Leagues <League>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(1)]
	private readonly IReadOnlyList<IDataModelItem> <Loot>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <CrystalLeagueRewardPosition>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly bool <IsAutoClaim>k__BackingField; //Field offset: 0x24

	public override int CrystalLeagueRewardPosition
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override bool IsAutoClaim
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override Leagues League
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(1)]
	public override IReadOnlyList<IDataModelItem> Loot
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	[NullableContext(1)]
	public DataEventArenaRewardClaimed(Leagues league, IReadOnlyList<IDataModelItem> loot, int crystalLeagueRewardPosition, bool isAutoClaim) { }

	[CompilerGenerated]
	public override int get_CrystalLeagueRewardPosition() { }

	[CompilerGenerated]
	public override bool get_IsAutoClaim() { }

	[CompilerGenerated]
	public override Leagues get_League() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override IReadOnlyList<IDataModelItem> get_Loot() { }

}

