namespace System.ComponentModel;

public class AsyncCompletedEventArgs : EventArgs
{
	private readonly Exception error; //Field offset: 0x10
	private readonly bool cancelled; //Field offset: 0x18
	private readonly object userState; //Field offset: 0x20

	[SRDescription("True if operation was cancelled.")]
	public bool Cancelled
	{
		 get { } //Length: 8
	}

	[SRDescription("Exception that occurred during operation.  Null if no error.")]
	public Exception Error
	{
		 get { } //Length: 8
	}

	[SRDescription("User-supplied state to identify operation.")]
	public object UserState
	{
		 get { } //Length: 8
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", True)]
	public AsyncCompletedEventArgs() { }

	public AsyncCompletedEventArgs(Exception error, bool cancelled, object userState) { }

	public bool get_Cancelled() { }

	public Exception get_Error() { }

	public object get_UserState() { }

	protected void RaiseExceptionIfNecessary() { }

}

