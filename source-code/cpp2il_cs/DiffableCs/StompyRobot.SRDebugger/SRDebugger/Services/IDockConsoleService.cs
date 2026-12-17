namespace SRDebugger.Services;

public interface IDockConsoleService
{

	public ConsoleAlignment Alignment
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool IsExpanded
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool IsVisible
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public ConsoleAlignment get_Alignment() { }

	public bool get_IsExpanded() { }

	public bool get_IsVisible() { }

	public void set_Alignment(ConsoleAlignment value) { }

	public void set_IsExpanded(bool value) { }

	public void set_IsVisible(bool value) { }

}

