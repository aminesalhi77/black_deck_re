namespace BlackDeck.Data;

public sealed class TowerCheckpointProgress : ITowerCheckpointProgress
{
	[CompilerGenerated]
	private int <GoldCollected>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <DefeatedEnemies>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private int <StartFloor>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <ChestCollected>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private int <MaxProgress>k__BackingField; //Field offset: 0x20

	[JsonProperty("chest_collected")]
	public override int ChestCollected
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("defeated_enemies")]
	public override int DefeatedEnemies
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("gold_collected")]
	public override int GoldCollected
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("max_progress")]
	public override int MaxProgress
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("start_floor")]
	public override int StartFloor
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public TowerCheckpointProgress() { }

	[CompilerGenerated]
	public override int get_ChestCollected() { }

	[CompilerGenerated]
	public override int get_DefeatedEnemies() { }

	[CompilerGenerated]
	public override int get_GoldCollected() { }

	[CompilerGenerated]
	public override int get_MaxProgress() { }

	[CompilerGenerated]
	public override int get_StartFloor() { }

	[CompilerGenerated]
	public override void set_ChestCollected(int value) { }

	[CompilerGenerated]
	public override void set_DefeatedEnemies(int value) { }

	[CompilerGenerated]
	public override void set_GoldCollected(int value) { }

	[CompilerGenerated]
	public override void set_MaxProgress(int value) { }

	[CompilerGenerated]
	public override void set_StartFloor(int value) { }

}

