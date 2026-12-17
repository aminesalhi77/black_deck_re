namespace System.ComponentModel;

public class ProgressChangedEventArgs : EventArgs
{
	private readonly int progressPercentage; //Field offset: 0x10
	private readonly object userState; //Field offset: 0x18

	[SRDescription("Percentage progress made in operation.")]
	public int ProgressPercentage
	{
		 get { } //Length: 8
	}

	[SRDescription("User-supplied state to identify operation.")]
	public object UserState
	{
		 get { } //Length: 8
	}

	public ProgressChangedEventArgs(int progressPercentage, object userState) { }

	public int get_ProgressPercentage() { }

	public object get_UserState() { }

}

