namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataEventGuildQuestRewardCollected : IDataEventGuildQuestRewardCollected, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly string <QuestId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IReadOnlyList<IDataModelItem> <Rewards>k__BackingField; //Field offset: 0x18

	public override string QuestId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IReadOnlyList<IDataModelItem> Rewards
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataEventGuildQuestRewardCollected(string questId, IReadOnlyList<IDataModelItem> rewards) { }

	[CompilerGenerated]
	public override string get_QuestId() { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelItem> get_Rewards() { }

}

