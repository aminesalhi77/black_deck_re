namespace BlackDeck.Data.V1192;

public sealed class DataModelMission
{
	[CompilerGenerated]
	private int <Index>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <Collected>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private int <ValueCurrent>k__BackingField; //Field offset: 0x18

	[JsonProperty("c")]
	public private bool Collected
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	[JsonProperty("i")]
	public private int Index
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("v")]
	public private int ValueCurrent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public DataModelMission(int index, bool collected, int value) { }

	[CompilerGenerated]
	public bool get_Collected() { }

	[CompilerGenerated]
	public int get_Index() { }

	[CompilerGenerated]
	public int get_ValueCurrent() { }

	[CompilerGenerated]
	private void set_Collected(bool value) { }

	[CompilerGenerated]
	private void set_Index(int value) { }

	[CompilerGenerated]
	private void set_ValueCurrent(int value) { }

}

