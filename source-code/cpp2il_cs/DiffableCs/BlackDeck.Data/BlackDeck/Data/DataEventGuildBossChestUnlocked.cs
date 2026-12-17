namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataEventGuildBossChestUnlocked : IDataEventGuildBossChestUnlocked, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly IConfigGuildBossDifficulty <BossDifficultyConfig>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <ChestId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly long <Damage>k__BackingField; //Field offset: 0x20

	public override IConfigGuildBossDifficulty BossDifficultyConfig
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override string ChestId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override long Damage
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataEventGuildBossChestUnlocked(IConfigGuildBossDifficulty bossDifficultyConfig, string chestId, long damage) { }

	[CompilerGenerated]
	public override IConfigGuildBossDifficulty get_BossDifficultyConfig() { }

	[CompilerGenerated]
	public override string get_ChestId() { }

	[CompilerGenerated]
	public override long get_Damage() { }

}

