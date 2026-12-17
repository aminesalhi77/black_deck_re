namespace System.ComponentModel;

public interface INotifyDataErrorInfo
{

	public event EventHandler<DataErrorsChangedEventArgs> ErrorsChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public bool HasErrors
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_ErrorsChanged(EventHandler<DataErrorsChangedEventArgs> value) { }

	public bool get_HasErrors() { }

	public IEnumerable GetErrors(string propertyName) { }

	[CompilerGenerated]
	public void remove_ErrorsChanged(EventHandler<DataErrorsChangedEventArgs> value) { }

}

