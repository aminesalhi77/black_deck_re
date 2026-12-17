namespace System.Net;

[EditorBrowsable(EditorBrowsableState::Never (1))]
public class WriteStreamClosedEventArgs : EventArgs
{

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", True)]
	public Exception Error
	{
		 get { } //Length: 8
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", True)]
	public WriteStreamClosedEventArgs() { }

	public Exception get_Error() { }

}

