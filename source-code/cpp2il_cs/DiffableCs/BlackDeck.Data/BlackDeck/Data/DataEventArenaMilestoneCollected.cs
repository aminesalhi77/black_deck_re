namespace BlackDeck.Data;

public sealed class DataEventArenaMilestoneCollected : IDataEventArenaMilestoneCollected, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private int <LostBattles>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <MilestoneTier>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private bool <IsAutoCollect>k__BackingField; //Field offset: 0x18

	public override bool IsAutoCollect
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public override int LostBattles
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override int MilestoneTier
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public DataEventArenaMilestoneCollected() { }

	[CompilerGenerated]
	public override bool get_IsAutoCollect() { }

	[CompilerGenerated]
	public override int get_LostBattles() { }

	[CompilerGenerated]
	public override int get_MilestoneTier() { }

	[CompilerGenerated]
	public void set_IsAutoCollect(bool value) { }

	[CompilerGenerated]
	public void set_LostBattles(int value) { }

	[CompilerGenerated]
	public void set_MilestoneTier(int value) { }

}

