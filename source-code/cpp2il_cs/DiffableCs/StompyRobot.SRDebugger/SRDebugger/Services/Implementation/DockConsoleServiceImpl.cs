namespace SRDebugger.Services.Implementation;

[Service(typeof(IDockConsoleService))]
public class DockConsoleServiceImpl : IDockConsoleService
{
	private ConsoleAlignment _alignment; //Field offset: 0x10
	[Nullable(1)]
	private DockConsoleController _consoleRoot; //Field offset: 0x18
	private bool _didSuspendTrigger; //Field offset: 0x20
	private bool _isExpanded; //Field offset: 0x21
	private bool _isVisible; //Field offset: 0x22

	public override ConsoleAlignment Alignment
	{
		 get { } //Length: 8
		 set { } //Length: 148
	}

	public override bool IsExpanded
	{
		 get { } //Length: 8
		 set { } //Length: 196
	}

	public override bool IsVisible
	{
		 get { } //Length: 8
		 set { } //Length: 208
	}

	public DockConsoleServiceImpl() { }

	private void CheckTrigger() { }

	public override ConsoleAlignment get_Alignment() { }

	public override bool get_IsExpanded() { }

	public override bool get_IsVisible() { }

	private void Load() { }

	public override void set_Alignment(ConsoleAlignment value) { }

	public override void set_IsExpanded(bool value) { }

	public override void set_IsVisible(bool value) { }

}

