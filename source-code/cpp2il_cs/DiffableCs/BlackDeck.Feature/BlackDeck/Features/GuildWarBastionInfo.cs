namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarBastionInfo : IGuildWarBastionInfo
{
	[CompilerGenerated]
	private readonly NetworkGuildWarAction <Action>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(2)]
	private readonly NetworkGuildWarChampion <Champion>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <DeckId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <DeckIndex>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly int <SumAttackPoints>k__BackingField; //Field offset: 0x2C

	public override NetworkGuildWarAction Action
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(2)]
	public override NetworkGuildWarChampion Champion
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
	}

	public override string DeckId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int DeckIndex
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int SumAttackPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public GuildWarBastionInfo(NetworkGuildWarAction action, NetworkGuildWarChampion champion, string deckId, int deckIndex, int sumAttackPoints) { }

	public GuildWarBastionInfo(NetworkGuildWarChampion champion, string deckId, int deckIndex) { }

	[CompilerGenerated]
	public override NetworkGuildWarAction get_Action() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override NetworkGuildWarChampion get_Champion() { }

	[CompilerGenerated]
	public override string get_DeckId() { }

	[CompilerGenerated]
	public override int get_DeckIndex() { }

	[CompilerGenerated]
	public override int get_SumAttackPoints() { }

}

