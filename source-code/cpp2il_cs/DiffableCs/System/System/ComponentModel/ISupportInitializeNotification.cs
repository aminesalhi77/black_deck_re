namespace System.ComponentModel;

public interface ISupportInitializeNotification : ISupportInitialize
{

	public event EventHandler Initialized
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public bool IsInitialized
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_Initialized(EventHandler value) { }

	public bool get_IsInitialized() { }

	[CompilerGenerated]
	public void remove_Initialized(EventHandler value) { }

}

