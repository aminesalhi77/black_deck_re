namespace SRDebugger.Services;

public interface IDebugTriggerService
{

	public bool IsEnabled
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public PinAlignment Position
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool ShowErrorNotification
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool get_IsEnabled() { }

	public PinAlignment get_Position() { }

	public bool get_ShowErrorNotification() { }

	public void set_IsEnabled(bool value) { }

	public void set_Position(PinAlignment value) { }

	public void set_ShowErrorNotification(bool value) { }

}

