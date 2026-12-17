namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardSkinsFilterWindowData : WindowData
{
	[CompilerGenerated]
	private int <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <Faction>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private int <Tribe>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <Rarity>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly Action<Int32, Int32, Int32, Int32> <Callback>k__BackingField; //Field offset: 0x20

	public Action<Int32, Int32, Int32, Int32> Callback
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public private int Faction
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private int Rarity
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private int Tribe
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private int Type
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public CardSkinsFilterWindowData(Action<Int32, Int32, Int32, Int32> callback, int type = 0, int faction = 0, int tribe = 0, int rarity = 0) { }

	[CompilerGenerated]
	public Action<Int32, Int32, Int32, Int32> get_Callback() { }

	[CompilerGenerated]
	public int get_Faction() { }

	[CompilerGenerated]
	public int get_Rarity() { }

	[CompilerGenerated]
	public int get_Tribe() { }

	[CompilerGenerated]
	public int get_Type() { }

	[CompilerGenerated]
	private void set_Faction(int value) { }

	[CompilerGenerated]
	private void set_Rarity(int value) { }

	[CompilerGenerated]
	private void set_Tribe(int value) { }

	[CompilerGenerated]
	private void set_Type(int value) { }

	public void SetParams(int type, int faction, int tribe, int rarity) { }

}

