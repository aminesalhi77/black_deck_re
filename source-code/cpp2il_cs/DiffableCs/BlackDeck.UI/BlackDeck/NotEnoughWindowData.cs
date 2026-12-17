namespace BlackDeck;

public class NotEnoughWindowData : WindowData
{
	[CompilerGenerated]
	private readonly NotEnoughWindowType <WindowType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <ResourceNeeded>k__BackingField; //Field offset: 0x14

	public int ResourceNeeded
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public NotEnoughWindowType WindowType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public NotEnoughWindowData(NotEnoughWindowType windowType, int resourceNeeded = 1) { }

	[CompilerGenerated]
	public int get_ResourceNeeded() { }

	[CompilerGenerated]
	public NotEnoughWindowType get_WindowType() { }

}

