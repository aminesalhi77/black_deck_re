namespace System.ComponentModel;

public class RunWorkerCompletedEventArgs : AsyncCompletedEventArgs
{
	private object result; //Field offset: 0x28

	public object Result
	{
		 get { } //Length: 28
	}

	[Browsable(False)]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public object UserState
	{
		 get { } //Length: 8
	}

	public RunWorkerCompletedEventArgs(object result, Exception error, bool cancelled) { }

	public object get_Result() { }

	public object get_UserState() { }

}

