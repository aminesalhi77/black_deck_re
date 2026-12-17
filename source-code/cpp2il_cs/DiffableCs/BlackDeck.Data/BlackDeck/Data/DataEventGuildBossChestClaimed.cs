namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataEventGuildBossChestClaimed : IDataEventGuildBossChestClaimed, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly GuildBossDifficulty <BossDifficulty>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <BossName>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IReadOnlyList<IDataModelItem> <Rewards>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly string <ChestId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly bool <IsExtraChest>k__BackingField; //Field offset: 0x30

	public override GuildBossDifficulty BossDifficulty
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override string BossName
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override string ChestId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override bool IsExtraChest
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IReadOnlyList<IDataModelItem> Rewards
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataEventGuildBossChestClaimed(GuildBossDifficulty bossDifficulty, string bossName, IReadOnlyList<IDataModelItem> rewards, string chestId, bool isExtraChest) { }

	[CompilerGenerated]
	public override GuildBossDifficulty get_BossDifficulty() { }

	[CompilerGenerated]
	public override string get_BossName() { }

	[CompilerGenerated]
	public override string get_ChestId() { }

	[CompilerGenerated]
	public override bool get_IsExtraChest() { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelItem> get_Rewards() { }

}

