namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class TowerCardID : ITowerCardID
{
	[CompilerGenerated]
	private readonly string <CardID>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <Level>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <CagedLevel>k__BackingField; //Field offset: 0x1C

	public private override int CagedLevel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override string CardID
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public private override int Level
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public TowerCardID(string cardID, int level, int cagedLevel) { }

	[CompilerGenerated]
	public override int get_CagedLevel() { }

	[CompilerGenerated]
	public override string get_CardID() { }

	[CompilerGenerated]
	public override int get_Level() { }

	[CompilerGenerated]
	private void set_CagedLevel(int value) { }

	[CompilerGenerated]
	private void set_Level(int value) { }

	public override void SetCagedLevel(int cagedLevel) { }

	public override void SetLevel(int level) { }

}

