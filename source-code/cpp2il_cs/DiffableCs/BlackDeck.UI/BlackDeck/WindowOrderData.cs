namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class WindowOrderData
{
	[CompilerGenerated]
	private readonly IBaseWindow <Window>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly WindowData <WindowData>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <Order>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly WindowOpenWhen <Condition>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly bool <NoUseTimeScale>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <Completed>k__BackingField; //Field offset: 0x29

	public bool Completed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public WindowOpenWhen Condition
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool NoUseTimeScale
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int Order
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IBaseWindow Window
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public WindowData WindowData
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public WindowOrderData(IBaseWindow window, WindowData windowData, int order, WindowOpenWhen condition, bool noUseTimeScale = false) { }

	[CompilerGenerated]
	public bool get_Completed() { }

	[CompilerGenerated]
	public WindowOpenWhen get_Condition() { }

	[CompilerGenerated]
	public bool get_NoUseTimeScale() { }

	[CompilerGenerated]
	public int get_Order() { }

	[CompilerGenerated]
	public IBaseWindow get_Window() { }

	[CompilerGenerated]
	public WindowData get_WindowData() { }

	[CompilerGenerated]
	public void set_Completed(bool value) { }

}

