namespace BlackDeck.Data;

public sealed class DataEventGuildWarRewardClaimed : IDataEventGuildWarRewardClaimed, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly int <Amount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(1)]
	private readonly string <Source>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly bool <IsOffenseMvp>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly bool <IsDefenseMvp>k__BackingField; //Field offset: 0x21

	public override int Amount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override bool IsDefenseMvp
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override bool IsOffenseMvp
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(1)]
	public override string Source
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	[NullableContext(1)]
	public DataEventGuildWarRewardClaimed(int ammount, string source, bool isOffenseMvp, bool isDefenseMvp) { }

	[CompilerGenerated]
	public override int get_Amount() { }

	[CompilerGenerated]
	public override bool get_IsDefenseMvp() { }

	[CompilerGenerated]
	public override bool get_IsOffenseMvp() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override string get_Source() { }

}

