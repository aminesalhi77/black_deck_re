namespace System.ComponentModel;

public static class AsyncOperationManager
{

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static SynchronizationContext SynchronizationContext
	{
		 get { } //Length: 100
		 set { } //Length: 8
	}

	public static AsyncOperation CreateOperation(object userSuppliedState) { }

	public static SynchronizationContext get_SynchronizationContext() { }

	public static void set_SynchronizationContext(SynchronizationContext value) { }

}

